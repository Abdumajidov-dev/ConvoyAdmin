// ===========================================
// GLOBAL VARIABLES
// ===========================================

let map;
let markers = {}; // { employeeId: marker }
let markerClusterGroup;
let routePolyline = null;
let visitMarkers = [];
let isRealtimeMode = true;

// ===========================================
// MAP INITIALIZATION
// ===========================================

/**
 * Initialize map on page load
 */
function initMap() {
    // Create map centered on Tashkent, Uzbekistan (default location)
    map = L.map('map').setView([41.2995, 69.2401], 12);

    // Add OpenStreetMap tiles
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
        maxZoom: 19
    }).addTo(map);

    // Initialize marker cluster group for better performance
    markerClusterGroup = L.markerClusterGroup({
        maxClusterRadius: 50,
        spiderfyOnMaxZoom: true,
        showCoverageOnHover: false,
        zoomToBoundsOnClick: true
    });
    map.addLayer(markerClusterGroup);

    console.log('[MAP] ✅ Map initialized successfully');

    // Notify C# that map is ready
    console.log('[MAP] Sending MapReady event to C#');
    notifyCSharp('MapReady', {});
}

// ===========================================
// REAL-TIME MODE FUNCTIONS
// ===========================================

/**
 * Adds or updates an employee marker in real-time mode
 * Called from C# when SignalR receives location update
 */
function updateEmployeeMarker(data) {
    const { employeeId, lat, lng, name, speed } = data;
    console.log('[MAP] updateEmployeeMarker called:', { employeeId, lat, lng, name, speed, isRealtimeMode });

    if (!isRealtimeMode) {
        console.log('[MAP] Not in realtime mode, skipping marker update');
        return;
    }

    const position = [lat, lng];

    if (markers[employeeId]) {
        console.log('[MAP] Updating existing marker for employee', employeeId);
        // Update existing marker position
        markers[employeeId].setLatLng(position);

        // Update tooltip content
        updateTooltip(markers[employeeId], name, speed, null);
    } else {
        console.log('[MAP] Creating new marker for employee', employeeId);
        // Create new marker
        const initials = getInitials(name);
        const icon = L.divIcon({
            className: 'custom-div-icon',
            html: `<div class="employee-marker" data-employee-id="${employeeId}">${initials}</div>`,
            iconSize: [32, 32],
            iconAnchor: [16, 16]
        });

        const marker = L.marker(position, { icon: icon });

        // Create tooltip
        updateTooltip(marker, name, speed, null);

        // Add click handler
        marker.on('click', () => {
            notifyCSharp('MarkerClicked', { employeeId: employeeId });
        });

        // Add to cluster group
        markerClusterGroup.addLayer(marker);
        markers[employeeId] = marker;

        console.log('[MAP] Marker created and added to map. Total markers:', Object.keys(markers).length);
    }
}

/**
 * Removes an employee marker (when employee goes offline)
 */
function removeEmployeeMarker(employeeId) {
    if (markers[employeeId]) {
        markerClusterGroup.removeLayer(markers[employeeId]);
        delete markers[employeeId];
    }
}

/**
 * Clears all employee markers
 */
function clearAllMarkers() {
    markerClusterGroup.clearLayers();
    markers = {};
}

// ===========================================
// HISTORY MODE FUNCTIONS
// ===========================================

/**
 * Switches to history mode and displays route polyline
 * Called from C# when user selects date filter
 */
function showHistoricalRoute(data) {
    const { points, visits } = data;
    isRealtimeMode = false;

    points.map(p => console.log(p));

    // Clear real-time markers
    clearAllMarkers();
    clearRoute();

    if (!points || points.length === 0) {
        return;
    }

    // Draw polyline for the route
    const latLngs = points.map(p => [p.lat, p.lng]);
    routePolyline = L.polyline(latLngs, {
        color: '#2196F3',
        weight: 3,
        opacity: 0.7,
        smoothFactor: 1
    }).addTo(map);

    // Add visit markers
    if (visits && visits.length > 0) {
        const totalVisits = visits.length;
        visits.forEach((visit, index) => {
            const isFirst = index === 0;
            const isLast = index === totalVisits - 1;
            addVisitMarker(visit, isFirst, isLast);
        });
    }

    // Fit map to route bounds
    map.fitBounds(routePolyline.getBounds(), { padding: [50, 50] });
}

/**
 * Adds a visit marker to the map
 * @param {Object} visit - Visit data
 * @param {boolean} isFirst - True if this is the first visit (start point)
 * @param {boolean} isLast - True if this is the last visit (end point)
 */
function addVisitMarker(visit, isFirst = false, isLast = false) {
    // Determine marker class and size based on position
    let markerClass = 'visit-marker';
    let iconSize = [24, 24];
    let iconAnchor = [12, 12];
    let tooltipOffset = [0, -12];
    let label = visit.number;

    if (isFirst) {
        markerClass = 'visit-marker-start';
        iconSize = [36, 36];
        iconAnchor = [18, 18];
        tooltipOffset = [0, -28];
        label = 'START';
    } else if (isLast) {
        markerClass = 'visit-marker-end';
        iconSize = [36, 36];
        iconAnchor = [18, 18];
        tooltipOffset = [0, -28];
        label = 'END';
    }

    const icon = L.divIcon({
        className: 'custom-div-icon',
        html: `<div class="${markerClass}">${label}</div>`,
        iconSize: iconSize,
        iconAnchor: iconAnchor
    });

    const marker = L.marker([visit.lat, visit.lng], { icon: icon });

    // Create detailed tooltip for visit
    let tooltipContent = '';
    if (isFirst) {
        tooltipContent = `
            <strong>🚀 START - Visit #${visit.number}</strong><br>
            ${visit.timeRange}<br>
            Duration: ${visit.duration}
        `;
    } else if (isLast) {
        tooltipContent = `
            <strong>🏁 END - Visit #${visit.number}</strong><br>
            ${visit.timeRange}<br>
            Duration: ${visit.duration}
        `;
    } else {
        tooltipContent = `
            <strong>Visit #${visit.number}</strong><br>
            ${visit.timeRange}<br>
            Duration: ${visit.duration}
        `;
    }

    marker.bindTooltip(tooltipContent, {
        permanent: false,
        direction: 'top',
        offset: tooltipOffset
    });

    marker.addTo(map);
    visitMarkers.push(marker);
}

/**
 * Clears historical route and visit markers
 */
function clearRoute() {
    if (routePolyline) {
        map.removeLayer(routePolyline);
        routePolyline = null;
    }

    visitMarkers.forEach(marker => map.removeLayer(marker));
    visitMarkers = [];
}

/**
 * Switches back to real-time mode
 */
function switchToRealtimeMode() {
    isRealtimeMode = true;
    clearRoute();
    // Markers will be added as SignalR updates arrive
}

// ===========================================
// MAP INTERACTION FUNCTIONS
// ===========================================

/**
 * Centers map on specific employee
 */
function centerOnEmployee(data) {
    const employeeId = data.employeeId;
    if (markers[employeeId]) {
        const latLng = markers[employeeId].getLatLng();
        map.setView(latLng, 15);

        // Highlight selected marker
        highlightMarker({ employeeId: employeeId });
    }
}

/**
 * Centers map on specific coordinates
 */
function centerOnLocation(lat, lng, zoom) {
    map.setView([lat, lng], zoom || 15);
}

/**
 * Highlights a specific marker
 */
function highlightMarker(data) {
    const employeeId = data.employeeId;
    // Remove highlight from all markers
    Object.values(markers).forEach(marker => {
        const element = marker.getElement();
        if (element) {
            const div = element.querySelector('.employee-marker');
            if (div) div.classList.remove('selected');
        }
    });

    // Highlight selected marker
    if (markers[employeeId]) {
        const element = markers[employeeId].getElement();
        if (element) {
            const div = element.querySelector('.employee-marker');
            if (div) div.classList.add('selected');
        }
    }
}

/**
 * Fits map to show all markers
 */
function fitAllMarkers() {
    if (Object.keys(markers).length > 0) {
        const group = L.featureGroup(Object.values(markers));
        map.fitBounds(group.getBounds(), { padding: [50, 50] });
    }
}

// ===========================================
// HELPER FUNCTIONS
// ===========================================

/**
 * Gets initials from full name (first letters of first and last name)
 */
function getInitials(name) {
    if (!name) return '?';

    const parts = name.trim().split(' ');
    if (parts.length === 1) {
        return parts[0].charAt(0).toUpperCase();
    }

    return (parts[0].charAt(0) + parts[parts.length - 1].charAt(0)).toUpperCase();
}

/**
 * Updates marker tooltip content
 */
function updateTooltip(marker, name, speed, timestamp) {
    let content = `<strong>${name}</strong>`;

    if (speed !== null && speed !== undefined) {
        content += `<br>Speed: ${speed.toFixed(1)} km/h`;
    }

    if (timestamp) {
        content += `<br>Time: ${timestamp}`;
    }

    marker.bindTooltip(content, {
        permanent: false,
        direction: 'top',
        offset: [0, -16]
    });
}

/**
 * Notifies C# application of events via WebView2
 */
function notifyCSharp(eventName, data) {
    if (window.chrome && window.chrome.webview) {
        window.chrome.webview.postMessage({
            event: eventName,
            data: data
        });
    }
}

// ===========================================
// INITIALIZATION
// ===========================================

// Initialize map when DOM is ready
document.addEventListener('DOMContentLoaded', initMap);
