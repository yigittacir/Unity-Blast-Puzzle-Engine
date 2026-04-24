# Unity Blast Puzzle Engine

Bu proje, mobil oyun sektöründe sıkça kullanılan **Collapse/Blast** mekaniğinin (Toon Blast, Pet Rescue Saga vb.) Unity motoru ile optimize edilmiş bir prototipidir. Proje, dinamik bir ızgara sistemi üzerinde aynı renkteki blokların tespit edilmesi, patlatılması ve boşlukların akıllı bir şekilde doldurulması prensibiyle çalışır.

## 🚀 Proje Özellikleri

Proje, teknik gereksinim dökümanında belirtilen tüm kuralları ve performans kriterlerini karşılayacak şekilde tasarlanmıştır:

* **Dinamik Izgara Yapısı:** $M \times N$ boyutlarında (2x2 ile 10x10 arası) tamamen ayarlanabilir oyun alanı.
* **Değişken Renk Havuzu:** 1 ile 6 arasında farklı renk seçeneği desteği.
* **Grup Bazlı İkon Sistemi:** Blokların üzerindeki ikonlar, bağlı oldukları grubun büyüklüğüne göre (A, B ve C limitleri) gerçek zamanlı olarak değişir.
* **Deadlock (Kilitlenme) Kontrolü:** Tahta üzerinde patlatılabilecek grup kalmadığında otomatik olarak algılanır ve "körlemesine" olmayan akıllı bir karıştırma (shuffle) algoritması devreye girer.
* **Yerçekimi ve Doldurma:** Patlayan blokların üstündeki bloklar aşağı düşer ve boş kalan alanlar üstten yeni bloklarla doldurulur.

## 🛠 Teknik Uygulama (Mühendislik Yaklaşımı)

Bir yazılım mühendisi olarak projede şu teknik çözümler uygulanmıştır:

### 1. Grup Tespiti: Breadth-First Search (BFS)
Blokların eşleşme kontrolü için `GridManager.cs` içinde **BFS (Genişlik Öncelikli Arama)** algoritması kullanılmıştır. Bu, komşu blokların renklerini tarayarak en verimli şekilde grup oluşturulmasını sağlar. Algoritma, `HashSet` kullanarak ziyaret edilen blokları takip eder ve gereksiz hesaplamaların önüne geçer.

### 2. Durum Yönetimi ve Asenkron İşlemler
Oyunun akışı (patlama -> düşme -> yeni blok doğuşu -> ikon güncelleme) `HandleBoardUpdate` adlı bir **Coroutine** ile yönetilir. Bu sayede:
* Kullanıcı girişleri, animasyonlar bitene kadar kilitlenerek hatalar önlenir.
* Blokların düşme hareketi `Time.deltaTime` ve `Vector3.MoveTowards` kullanılarak pürüzsüz bir animasyon haline getirilir.

### 3. Esnek Veri Yapısı (Color Database)
Blokların görselleri için `[System.Serializable]` bir sınıf (`ColorSprites`) kullanılmıştır. Bu yapı, oyun tasarımcısının Unity Editor üzerinden kod yazmadan yeni renkler ve ikonlar eklemesine olanak tanır.

## 📦 Kurulum ve Çalıştırma

1.  **Unity Sürümü:** Proje Unity 2021.3+ sürümü ile uyumludur.
2.  **Input System:** Projede Unity'nin yeni **Input System** paketi kullanılmıştır.
3.  **Başlatma:**
    * `GridManager` objesindeki `M` (Satır) ve `N` (Sütun) değerlerini belirleyin.
    * `Color Database` listesine en az `K` sayısı kadar renk ve ilgili ikonları (Default, A, B, C) ekleyin.
    * Play butonuna basarak oyunu başlatın.

## 📈 Gelecek Geliştirmeler (Optimizations)
Projenin temel odak noktası performanstır. Bir sonraki aşamada şu geliştirmeler planlanmaktadır:
* **Object Pooling:** Sürekli `Instantiate` ve `Destroy` yapmak yerine, patlayan blokları bir havuzda tutup yeniden kullanarak bellek (Memory) optimizasyonu sağlamak.
* **Command Pattern:** Hamlelerin geri alınabilmesi (Undo) özelliği için komut yapısına geçiş.
