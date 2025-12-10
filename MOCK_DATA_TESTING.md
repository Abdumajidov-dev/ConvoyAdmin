# 🧪 Mock Data Testing Guide

## 📋 Test Ma'lumotlari

Mock data generator 2 ta haydovchi uchun 2 kunlik realistik GPS marshrut yaratadi.

### 🚗 Haydovchilar

**Haydovchi 1** (ID: 1)
- Telefon: +998901234567
- Hudud: Shimoliy Andijon
- Ish rejasi: 09:00-17:30

**Haydovchi 2** (ID: 2)
- Telefon: +998901234568
- Hudud: Janubiy Andijon
- Ish rejasi: 09:00-18:15

---

## 📍 Marshrut Detallari

### **Kun 1: 2 kun oldin** (DateTime.Today.AddDays(-2))

#### Haydovchi 1 - Shimoliy marshrut
| Vaqt | Joy | Tur | Davomiyligi |
|------|-----|-----|-------------|
| 09:00-09:30 | Uydan Office ga | Harakat | 30 min |
| 09:30-10:00 | Office | ✅ Visit #1 | 30 min |
| 10:00-10:20 | Do'kon #1 ga | Harakat | 20 min |
| 10:20-11:00 | Do'kon #1 | ✅ Visit #2 | 40 min |
| 11:00-11:15 | Do'kon #2 ga | Harakat | 15 min |
| 11:15-11:45 | Do'kon #2 | ✅ Visit #3 | 30 min |
| 11:45-12:00 | Restoranga | Harakat | 15 min |
| 12:00-13:00 | Tushlik | ✅ Visit #4 | 60 min |
| 13:00-13:25 | Bozorga | Harakat | 25 min |
| 13:25-14:30 | Bozor | ✅ Visit #5 | 65 min |
| 14:30-14:50 | Do'kon #3 ga | Harakat | 20 min |
| 14:50-15:20 | Do'kon #3 | ✅ Visit #6 | 30 min |
| 15:20-15:50 | Office ga | Harakat | 30 min |
| 15:50-17:00 | Office | ✅ Visit #7 | 70 min |
| 17:00-17:30 | Uyga | Harakat | 30 min |

**Jami:** 7 ta visit, ~480 location point

#### Haydovchi 2 - Janubiy marshrut
| Vaqt | Joy | Tur | Davomiyligi |
|------|-----|-----|-------------|
| 09:00-09:25 | Uydan Office ga | Harakat | 25 min |
| 09:25-10:00 | Office | ✅ Visit #1 | 35 min |
| 10:00-10:20 | Klient #1 ga | Harakat | 20 min |
| 10:20-11:30 | Klient #1 | ✅ Visit #2 | 70 min |
| 11:30-12:00 | Klient #2 ga | Harakat | 30 min |
| 12:00-13:10 | Klient #2 | ✅ Visit #3 | 70 min |
| 13:10-13:35 | Tushlikka | Harakat | 25 min |
| 13:35-14:40 | Tushlik | ✅ Visit #4 | 65 min |
| 14:40-15:05 | Klient #3 ga | Harakat | 25 min |
| 15:05-16:15 | Klient #3 | ✅ Visit #5 | 70 min |
| 16:15-16:45 | Office ga | Harakat | 30 min |
| 16:45-17:30 | Office | ✅ Visit #6 | 45 min |
| 17:30-18:00 | Uyga | Harakat | 30 min |

**Jami:** 6 ta visit, ~500 location point

---

### **Kun 2: Kecha** (DateTime.Today.AddDays(-1))

#### Haydovchi 1
| Vaqt | Joy | Tur | Davomiyligi |
|------|-----|-----|-------------|
| 08:30-09:00 | Uydan Office ga | Harakat | 30 min |
| 09:00-09:45 | Office | ✅ Visit #1 | 45 min |
| 09:45-10:10 | Mijoz #1 ga | Harakat | 25 min |
| 10:10-11:15 | Mijoz #1 | ✅ Visit #2 | 65 min |
| 11:15-11:40 | Mijoz #2 ga | Harakat | 25 min |
| 11:40-12:25 | Mijoz #2 | ✅ Visit #3 | 45 min |
| 12:25-12:50 | Uyga tushlikka | Harakat | 25 min |
| 12:50-14:00 | Uyda tushlik | ✅ Visit #4 | 70 min |
| 14:00-14:30 | Mijoz #3 ga | Harakat | 30 min |
| 14:30-15:40 | Mijoz #3 | ✅ Visit #5 | 70 min |
| 15:40-16:10 | Office ga | Harakat | 30 min |
| 16:10-17:00 | Office | ✅ Visit #6 | 50 min |
| 17:00-17:30 | Uyga | Harakat | 30 min |

**Jami:** 6 ta visit, ~460 location point

#### Haydovchi 2
| Vaqt | Joy | Tur | Davomiyligi |
|------|-----|-----|-------------|
| 08:45-09:15 | Uydan Office ga | Harakat | 30 min |
| 09:15-09:50 | Office | ✅ Visit #1 | 35 min |
| 09:50-10:20 | Supermarketga | Harakat | 30 min |
| 10:20-12:00 | Supermarket | ✅ Visit #2 | 100 min |
| 12:00-12:30 | Aptekaga | Harakat | 30 min |
| 12:30-13:20 | Apteka | ✅ Visit #3 | 50 min |
| 13:20-13:50 | Tushlikka | Harakat | 30 min |
| 13:50-15:00 | Tushlik | ✅ Visit #4 | 70 min |
| 15:00-15:35 | Bankga | Harakat | 35 min |
| 15:35-16:25 | Bank | ✅ Visit #5 | 50 min |
| 16:25-17:00 | Office ga | Harakat | 35 min |
| 17:00-17:45 | Office | ✅ Visit #6 | 45 min |
| 17:45-18:15 | Uyga | Harakat | 30 min |

**Jami:** 6 ta visit, ~550 location point

---

## 🧪 Qanday Test Qilish

### 1. Mock Mode ni Yoqish

`App.xaml.cs` faylida:

```csharp
// 🔧 TEST MODE: Set to true to use mock data without backend
private const bool USE_MOCK_DATA = true;  // ✅ true ga o'zgartiring
```

### 2. Applicationni Ishga Tushirish

```bash
dotnet run --project ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj
```

Yoki Visual Studio da **F5** bosing.

### 3. Debug Output Tekshirish

Visual Studio da **Output** oynasini oching (View → Output).

Quyidagilar ko'rinishi kerak:

```
========================================
🔧 TEST MODE: Using MockApiService
   - 2 employees (Haydovchi 1, Haydovchi 2)
   - 2 days of GPS data (2 days ago, yesterday)
   - Multiple visits/stops per day
   - Andijon city coordinates
========================================
[MockApiService] ✅ Initialized with 2 employees
[MockApiService] Employee 1: 940 location points
[MockApiService] Employee 2: 1050 location points
```

---

## ✅ Test Ssenariylari

### Test 1: Employees List Ko'rinishi

**Kutilgan natija:**
- 2 ta haydovchi ko'rinishi kerak
- Haydovchi 1
- Haydovchi 2
- Ikkalasi ham offline (chunki mock data o'tmishda)

### Test 2: Historical Filter - 2 Kun Oldin

**Qadamlar:**
1. **From Date:** Bugun sanasidan 2 kun oldin
2. **To Date:** Bugun sanasidan 2 kun oldin (bir xil kun)
3. Employee listdan **Haydovchi 1** ni tanlang
4. **Search** bosing

**Kutilgan natija:**
- Xaritada **ko'k polyline** chiziladi
- **7 ta numbered visit marker** ko'rinadi (1, 2, 3, 4, 5, 6, 7)
- O'ng panelda **7 ta visit** ko'rsatiladi:
  - Visit #1: Office (30 min)
  - Visit #2: Do'kon 1 (40 min)
  - Visit #3: Do'kon 2 (30 min)
  - Visit #4: Restoran/Tushlik (60 min)
  - Visit #5: Bozor (65 min)
  - Visit #6: Do'kon 3 (30 min)
  - Visit #7: Office (70 min)

### Test 3: Historical Filter - Kecha

**Qadamlar:**
1. **From Date:** Kecha
2. **To Date:** Kecha
3. Employee: **Haydovchi 2**
4. **Search** bosing

**Kutilgan natija:**
- Xaritada janubiy marshrut ko'rinadi
- **6 ta visit marker**
- Details panelda:
  - Visit #1: Office (35 min)
  - Visit #2: Supermarket (100 min) ⭐ Eng uzun
  - Visit #3: Apteka (50 min)
  - Visit #4: Tushlik (70 min)
  - Visit #5: Bank (50 min)
  - Visit #6: Office (45 min)

### Test 4: 2 Kunlik Diapazon

**Qadamlar:**
1. **From Date:** 2 kun oldin
2. **To Date:** Kecha
3. Employee: **Haydovchi 1**
4. **Search** bosing

**Kutilgan natija:**
- Ikkala kunning barcha visitlari ko'rinadi
- **13 ta visit jami** (Kun 1: 7, Kun 2: 6)
- Polyline juda uzun (ikkala kun)

### Test 5: CSV Export

**Qadamlar:**
1. Yuqoridagi filterlardan birini bajaring
2. **Export to CSV** tugmasini bosing
3. Faylni saqlang

**Kutilgan natija:**
- CSV fayl ochiladi Excel da
- Barcha visitlar bilan:
  - Employee info
  - Visit number
  - Location (lat, lng)
  - Start time
  - End time
  - Duration

### Test 6: Clear Filter

**Qadamlar:**
1. Historical mode da bo'lganda
2. **Clear Filter** bosing

**Kutilgan natija:**
- Real-time mode ga qaytadi
- Polyline va visit markerlar o'chadi
- Employee list ko'rinadi (lekin offline)

---

## 🔍 Marker Click Test

**Qadamlar:**
1. Historical route chizilganda
2. **Visit marker** ga click qiling (raqam bilan marker)

**Kutilgan natija:**
- Tooltip ochiladi:
  ```
  Visit #3
  11:15 - 11:45
  Duration: 30 min
  ```

---

## 🗺️ Xarita Koordinatalari

**Andijon shahri:**
- Markaz: 40.7821°N, 72.3442°E
- Shimoliy hudud: ~40.79°N
- Janubiy hudud: ~40.76°N

**Zoom:**
- Application ochilganda: Zoom 12
- Route ko'rsatilganda: Auto zoom (fitBounds)

---

## 🐛 Agar Muammo Bo'lsa

### Xarita ko'rinmayapti?
1. **F12** bosing (DevTools)
2. Console tabni tekshiring
3. Qizil xatolik bor mi?

### Visitlar ko'rinmayapti?
Debug oynasida quyidagilarni qidiring:
```
[VisitCalculationService] Found X visits
```

### Employee list bo'sh?
Debug oynasida quyidagilarni qidiring:
```
[MockApiService] GetAllEmployeesAsync called
[MockApiService] ✅ Returning 2 employees
```

---

## 💡 Mock Data Avzalliklari

### ✅ Backend kerak emas
- API server ishlamasa ham test qilish mumkin
- SignalR ulanishsiz ishlaydi

### ✅ Realistik ma'lumotlar
- Har bir visit 30-100 minut davom etadi
- Harakatlanish 15-35 minut
- GPS pointlar har 30 soniyada

### ✅ Takrorlanuvchi
- Har safar bir xil ma'lumot
- Test natijalari barqaror

---

## 🔄 Production Mode ga Qaytish

```csharp
// App.xaml.cs
private const bool USE_MOCK_DATA = false;  // ❌ false ga o'zgartiring
```

Endi real backend API dan ma'lumot olinadi.

---

## 📊 Jami Ma'lumotlar

- **Employees:** 2
- **Kunlar:** 2
- **Jami visitlar:** ~26 (Haydovchi 1: 13, Haydovchi 2: 13)
- **Jami location points:** ~2000+
- **GPS tezligi:** 2 point/minute (harakatda), 1 point/minute (turgan joyda)
- **Hudud:** Andijon shahri

---

## 🎯 Maqsad

Bu mock data bilan siz quyidagilarni test qilishingiz mumkin:

1. ✅ Historical filter ishlayaptimi?
2. ✅ Visit calculation to'g'rimi? (30m radius, 5min gap)
3. ✅ Polyline chizilaptimi?
4. ✅ Visit markerlar to'g'ri joyda mi?
5. ✅ CSV export ishlayaptimi?
6. ✅ Date range filter ishlayaptimi?
7. ✅ Employee selection ishlayaptimi?
8. ✅ UI responsiveness (2000+ pointlar bilan)

**Hammasi tayyor!** 🚀

Applicationni ishga tushiring va yuqoridagi testlarni bajaring!
