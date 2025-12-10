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
        visits.forEach(visit => {
            addVisitMarker(visit);
        });
    }

    // Fit map to route bounds
    map.fitBounds(routePolyline.getBounds(), { padding: [50, 50] });
}


export default showHistoricalRoute;