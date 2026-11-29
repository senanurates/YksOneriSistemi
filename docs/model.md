# Model Dokümanı: Eksik Konu Belirleme ve Çalışma Önerisi Algoritması

Sena Nur Ateş (230401055) · Danışman: Dr. Öğr. Üyesi Ali Murat Tiryaki
Durum: ara değerlendirme taslağı, sürüm 3 (sürüm 2: duyarlılık analizi, bölüm 9.3; sürüm 3: W_exam girdi kontrolü, NDCG@5, tüm duyarlılık tablolarının CSV çıktısı, protokol etiketleri, F_seans karşılaştırması (bölüm 9.4) ve politika kural uyumu (bölüm 9.5) eklendi). Sonuçlar yalnızca **ayar seti** (tohum 1000–1299) üzerindedir. Test seti henüz çalıştırılmamıştır.

Bu doküman kod (`src/Core`, `src/Simulation`) ile birebir uyumludur. Raporda yazmayan varsayımlar 6. bölümde ayrıca listelenmiştir.

---

## 1. Amaç

Bir öğrencinin bir konudaki ham verisinden (çözülen soru, doğru sayısı, son çalışmadan beri geçen gün) iki ayrı çıktı üretmek:

1. **Durum (Status):** Öğrencinin o konuda şu an yeterli olup olmadığına dair bilişsel yeterlilik teşhisi.
2. **Eylem (Action):** Öğrenciye önerilen pedagojik müdahale.

İkisi farklı sorulara cevap verir. Bir konu "Yeterli" iken "Tekrar" önerilebilir. Bu bir çelişki değildir.

Ayrıca **eksiklik/ihtiyaç skoru (D)** ile **çalışma önceliği (P)** ayrı kavramlardır. D konunun çalışma ihtiyacını, P ise sınav ağırlığı ve belirsizlik de hesaba katılmış sıralama skorunu verir.

---

## 2. Girdi verisi (`TopicProgress`)

| Alan | Sembol | Tür | Anlam |
|---|---|---|---|
| `SolvedCount` | N | tamsayı ≥ 0 | Çözülen soru sayısı |
| `CorrectCount` | C | tamsayı, 0 ≤ C ≤ N | Doğru cevap sayısı |
| `DaysSinceLastStudy` | Δt | gerçek ≥ 0 | Son çalışmadan beri geçen gün |
| `ExamWeight` | W_exam | gerçek > 0 | Konunun sınav ağırlığı (varsayılan 1,5) |
| `IdealIntervalDays` | T_ideal | gerçek > 0 | İdeal tekrar aralığı, gün (varsayılan 7) |
| `SessionsLast14Days` | S_14 | tamsayı ≥ 0, isteğe bağlı | Son 14 gündeki oturum sayısı. Yalnızca F seans modunda kullanılır |

Geçersiz girdi (C > N, negatif N, C veya Δt, T_ideal ≤ 0, W_exam ≤ 0, F seans modunda S_14 yok veya negatif) `ArgumentException` fırlatır.

---

## 3. Parametreler (`AlgorithmParameters`)

| Parametre | Varsayılan | Durum | Anlam |
|---|---|---|---|
| α | 4 | Modelleme varsayımı | Bayes önsel ağırlığı (sanal soru sayısı) |
| μ | 0,50 | Modelleme varsayımı | Önsel başarı beklentisi |
| K_min | 15 | Modelleme varsayımı | γ'nın doyum hızı |
| N_min | 5 | Sezgisel eşik | Karar için gereken en az soru sayısı |
| λ | 0,05 | Modelleme varsayımı | Unutma hızı (yarı ömür ln2/0,05 ≈ 13,9 gün) |
| w_a, w_r, w_f | 0,50; 0,30; 0,20 | Başlangıç değeri | D skoru bileşen ağırlıkları |
| StatusThresh | 0,50 | Eşik | S bunun altındaysa Durum = Eksik |
| DefThresh | 0,45 | Eşik | D bunun üstündeyse Tekrar |
| ExplorationCoef | 0,20 | Modelleme varsayımı | Keşif bonusu katsayısı |
| FrequencyMode | Interval | Model seçimi | F'nin kaynağı: Interval (Δt'den) veya Sessions (S_14'ten), bölüm 9.4 |
| SessionTarget | 4 | Rapor 5.3 | Sessions modunda 14 günde hedeflenen oturum sayısı |

Hiçbir parametre literatürden türetilmiş kesin bir değer değildir. Duyarlılık analizi ile sınanacaktır (λ ∈ {0,03; 0,05; 0,08}, N_min ∈ {3; 5; 8; 10}, eşikler ∈ {0,45; 0,50; 0,55}, ağırlıklar).

---

## 4. Formüller

Aşağıdaki tüm bileşenler **aynı yönde** yorumlanır: değer arttıkça konunun çalışma ihtiyacı artar (S ve R için (1 − ·) alınır).

| Sembol | Ad | Formül | Aralık |
|---|---|---|---|
| S | Bayes düzeltmeli başarı | (C + α·μ) / (N + α) | (0, 1) |
| γ | Örneklem ağırlığı | 1 − exp(−N / K_min) | [0, 1) |
| R | Bilgi tazeliği göstergesi | exp(−λ·Δt) | (0, 1] |
| F | Çalışma aralığı açığı | min(1, Δt / T_ideal) | [0, 1] |
| F_seans | Oturum sıklığı açığı (alternatif, varsayılan değil) | 1 − min(1, S_14 / 4) | [0, 1] |
| D | İhtiyaç skoru | w_a·(1 − S) + w_r·(1 − R) + w_f·F | [0, 1] |
| P | Öncelik skoru | D · W_exam · (1 + ExplorationCoef·(1 − γ)) | [0, 3,6] |

P'nin üst sınırı W_exam ∈ [1, 3] için 3 × 1,2 = 3,6'dır.

**Yorumlama uyarıları (hocanın istediği ayrımlar):**

- **γ istatistiksel bir güven düzeyi değildir.** Örneklem büyüklüğüne bağlı sezgisel bir ağırlık fonksiyonudur.
- **R, öğrencinin gerçekte ne kadar unuttuğunu ölçmez.** Son çalışma tarihine bağlı varsayımsal bir bilgi tazeliği göstergesidir.
- **R ve F ikisi de Δt'ye bağlıdır** (toplam ağırlık w_r + w_f = 0,50). Bu bir model kısıtıdır. F'nin son 14 gündeki oturum sayısından türetilen alternatifi (F_seans) bölüm 9.4'te sınanmıştır.
- **Yüksek D, kesin eksiklik demek değildir**, çalışma ihtiyacı demektir. Az soru çözülmüş bir konuda yüksek P, kesin eksiklik değil keşif önceliğidir.

---

## 5. Karar kuralları

### Durum (Status)

| Koşul | Durum |
|---|---|
| N < N_min | SeviyeTespitGerekli |
| N ≥ N_min ve S < StatusThresh | Eksik |
| N ≥ N_min ve S ≥ StatusThresh | Yeterli |

S tam 0,5 olduğunda (C = N/2) durum **Yeterli**'dir (koşul kesin küçüktür).

### Eylem (Action)

| Kural | Koşul | Eylem |
|---|---|---|
| K1 | N < N_min | SeviyeTespitIlaveSoru |
| K2 | Durum = Eksik | AcilKonuTekrari |
| K3 | Durum = Yeterli ve D ≥ DefThresh | Tekrar |
| K4 | Durum = Yeterli ve D < DefThresh | DuzenliDenemeIlePekistir |

### Sıralama

Konular P'ye göre büyükten küçüğe sıralanır.

### Matematiksel not

α = 4 ve μ = 0,5 için S < 0,5 koşulu 2C < N koşuyla **denktir** (her N için). Dolayısıyla Bayes düzeltmesi, eşik 0,50 iken "Eksik/Yeterli" etiketini naive C/N < 0,5 kuralına göre **değiştirmez**. Bayes'in etkisi S, D ve P değerlerinde, yani sıralamada görünür. Bu durum testle doğrulanmıştır (`EksikKurali_TumKombinasyonlar`).

---

## 6. Raporda açıkça yazmayan varsayımlar

| # | Varsayım | Nerede kullanıldı |
|---|---|---|
| 1 | **T_ideal = 7 gün** | Rapor 5.6 tablosunun yeniden hesabı, tüm deneyler |
| 2 | **W_exam = 1,5** | Rapor 5.6 senaryoları ve birim testleri |
| 3 | **Senaryo 5 için N = 70, C = 46** (rapor yalnızca C/N ≈ 0,65 veriyor, C bu çalışmada türetildi) | Birim testi |
| 4 | γ(1) gerçekte 0,0645 (rapor tablosunda 0,065) | Testlerde ±0,001 tolerans |
| 5 | Sentetik veride W_exam her konu için rastgele, {1,0; 1,5; 2,0; 2,5; 3,0}, θ'dan bağımsız | Sıralama deneyi |
| 6 | P4 profilinin gizli yeterliliği için rapor "bilinmiyor" diyor. Bu çalışmada θ ∈ [0,10; 0,90] alındı | Sentetik veri |
| 7 | Geçmiş cevaplar unutma başlamadan önceki yeterliliğe göre (olasılık θ) üretilir. Unutma yalnızca gerçek etiketi (θ_etkin) belirler | Sentetik veri |
| 8 | γ, S_max/S_min ve R tabloları ±0,001 toleransla karşılaştırılır. Rapor 5.6'daki 5 senaryonun S, γ, D, P değerleri ise rapordaki gibi 2 ondalığa yuvarlanarak karşılaştırılır (rapor tabloları yuvarlanmıştır) | Birim testleri |
| 9 | N_min duyarlılığı için raporda olmayan **ek bir karma örneklem profili** kullanıldı (bölüm 7) | Bölüm 9.3 (N_min) ve 9.5 (politika uyumu) |
| 10 | **S_14 tutarlılığı:** Δt > 14 ise S_14 = 0, Δt ≤ 14 ise S_14 ≥ 1 yapılır (son çalışma 14 günden eskiyse son 14 günde oturum olamaz). Yalnızca S_14 düzeltilir, rastgele sayı sırası değişmez | Sentetik veri. Önceki tüm sonuçlar birebir aynı kalmıştır (S_14 yalnızca bölüm 9.4 ve 9.5'te kullanılır) |
| 11 | **Uzman kural eşikleri** (N < 5, C/N < 0,50, C/N ≥ 0,70 ve Δt > 10) Ekim 2026 öneri raporundaki uzman kural setinden alındı. "Taze" için Δt ≤ 3, "ağır eksik" için W_exam ≥ 2,0 kullanıldı | Bölüm 9.5 |
| 12 | Sıralama kuralları için **karma öğrenci**: her tohumda 5 profilin her birinden ilk 2 konu (10 konu). Tek profilli öğrencide tüm konular aynı türden olduğu için bu kurallar sınanamaz | Bölüm 9.5 |

**Madde 7 önemlidir.** Raporun literal ifadesi (`θ_etkin = θ·exp(−λ_üretici·Δt)` ile cevap üretme) uygulansaydı, P3 profilinin geçmiş cevapları da unutmayla düşük çıkardı ve P3'ün amacı olan "başarısı yüksek ama unutmuş" öğrenci üretilemezdi. Kodda bu seçim `cevaplarUnutmaliUretilsin` bayrağı ile değiştirilebilir (varsayılan `false`).

---

## 7. Sentetik veri

### Üretim

Her öğrenci için 10 konu üretilir. Her konu için: gizli yeterlilik θ, üretici unutma hızı λ_üretici, Δt, N, son 14 gündeki oturum sayısı S_14 ve W_exam çekilir. Cevaplar θ olasılığıyla üretilir. **Gerçek eksik etiketi:** θ_etkin = θ·exp(−λ_üretici·Δt) < 0,50.

λ_üretici, algoritmanın λ = 0,05 değerinden bağımsız olarak profil aralığından çekilir (0,02–0,08).

### Profiller (kodda `Profiles.All`)

| Profil | θ | N | S_14 | Δt (gün) | λ_üretici | Sınanan davranış |
|---|---|---|---|---|---|---|
| P1 Düzenli | 0,65–0,85 | 40–80 | 4–8 | 1–5 | 0,03–0,05 | Gereksiz eksik atamasını önleme |
| P2 Kronik Başarısız | 0,20–0,40 | 35–70 | 2–5 | 1–7 | 0,04–0,06 | Kronik eksikleri yakalama |
| P3 Unutma Riski | 0,75–0,90 | 30–60 | 0 | 30–45 | 0,04–0,07 | Başarılı ama unutulmuş konu |
| P4 Düşük Örneklem | 0,10–0,90 | 1–3 | 0–1 | 1–20 | 0,02–0,08 | K1 kuralı |
| P5 Dinamik Gelişim | 0,40 → 0,75 | 50–90 | 5–9 | 1–3 | 0,05 | Kümülatif başarının geç güncellenmesi |

S_14 varsayılan algoritmada kullanılmaz (F, Δt'den türetilir). Yalnızca F seans modunda (bölüm 9.4) kullanılır. **S_14, θ'dan bağımsız üretilir**: gerçek eksik etiketi yalnızca θ, λ_üretici ve Δt'ye bağlıdır (bkz. bölüm 9.4 yorumu).

**Ek profil (raporda yok):** Yukarıdaki 5 profilde hiçbir konunun soru sayısı 4–29 aralığında değildir (P4 en çok 3, diğerleri en az 30). Bu yüzden N_min = 5, 8 ve 10 bu verilerle ayırt edilemez. N_min duyarlılığı için ayrıca bir **EK Karma Örneklem** profili kullanılmıştır: θ ∈ [0,40; 0,95], N ∈ [3, 30], Δt ∈ [1, 14] gün, λ_üretici ∈ [0,02; 0,06]. Bu profil yalnızca bölüm 9.3'teki N_min analizinde ve bölüm 9.5'teki politika uyumunda kullanılır, diğer deneylere dahil değildir. Tohumlar: baseSeed + 300 + s (ana deney tohumlarıyla çakışmaz).

### Tohum ve tekrarlanabilirlik

- Tohum = `baseSeed + 10·s + profilIndeksi`, s = 0…29.
- **Ayar seti:** baseSeed = 1000 (tohum 1000–1299). **Test seti:** baseSeed = 5000 (5000–5299).
- Test seti kodda kilitlidir. Yalnızca `... test nihai` argümanıyla çalışır.
- Tüm sonuçlar `ciktilar/` altına CSV olarak yazılır (tohum dahil): `ornek_ogrenciler.csv`, `metrik_<set>.csv`, `siralama_<set>.csv`, `duyarlilik_<set>.csv`, `duyarlilik_bayes_<set>.csv`, `duyarlilik_nmin_<set>.csv`, `fseans_<set>.csv`, `politika_<set>.csv`. Sınır analizi (bölüm 8) yalnızca konsola yazılır ve birim testleriyle doğrulanır.

---

## 8. Doğrulama (birim testleri ve sınır analizi)

`dotnet test`: **50 test, 50 geçti.** İçerik: rapor 5.6'daki 5 senaryo (S, γ, D, P, Durum, Eylem), N = 4 → 5 geçişi, γ ve S_max/S_min tabloları, R tablosu (9 hücre), "Eksik ⇔ 2C < N" kuralı (N = 5…40), N < N_min için karar verilmemesi, DefThresh sınırı, sıralama geçersiz girdi (C > N, C < 0, Δt < 0, W_exam ≤ 0, T_ideal ≤ 0) ve F seans modu (F_seans tablosu, S_14'ün varsayılan modda sonucu değiştirmemesi, senaryo 3'ün S_14 = 4 ve 0 için sonucu, S_14 eksik/negatif girdi).

### Örneklem büyüklüğüne göre davranış (dt = 1 gün)

| N | γ | S_max | S_min | N ≥ 5 iken en büyük C (Eksik) |
|---|---|---|---|---|
| 1 | 0,064 | 0,600 | 0,400 | karar yok |
| 3 | 0,181 | 0,714 | 0,286 | karar yok |
| 4 | 0,234 | 0,750 | 0,250 | karar yok |
| 5 | 0,283 | 0,778 | 0,222 | C = 2 (C/N = 0,400) |
| 10 | 0,487 | 0,857 | 0,143 | C = 4 (C/N = 0,400) |
| 15 | 0,632 | 0,895 | 0,105 | C = 7 (C/N = 0,467) |
| 30 | 0,865 | 0,941 | 0,059 | C = 14 (C/N = 0,467) |

### "Eksik" deme olasılığı (gerçek yeterlilik θ, binom, analitik)

| N | θ = 0,4 | θ = 0,5 | θ = 0,6 | θ = 0,7 |
|---|---|---|---|---|
| 5 | 0,683 | 0,500 | 0,317 | 0,163 |
| 10 | 0,633 | 0,377 | 0,166 | 0,047 |
| 15 | 0,787 | 0,500 | 0,213 | 0,050 |
| 30 | 0,825 | 0,428 | 0,097 | 0,006 |
| 50 | 0,902 | 0,444 | 0,057 | 0,001 |

θ = 0,6 olan yeterli bir öğrenciye yanlışlıkla "Eksik" denme olasılığı N = 5'te %31,7, N = 30'da %9,7'dir. **N_min = 5 mutlak bir optimum değil, erken cezalandırmayı önleyen sezgisel bir eşiktir.** γ(5) = 0,283 iken karar verilmesinin bedeli budur.

### N = 4 → N = 5 geçişi (dt = 1)

N = 4'te tüm C değerleri SeviyeTespitGerekli. N = 5'te C = 0, 1, 2 → Eksik / AcilKonuTekrari, C = 3, 4, 5 → Yeterli / DuzenliDenemeIlePekistir. Karar, skorlar sürekli değişirken (D: 0,356 → 0,377) eşik kuralı nedeniyle aniden değişir.

### D = 0,45 eşiği (Pekistir → Tekrar)

| N, C | dt (gün) | D | Eylem |
|---|---|---|---|
| 45, 40 | 18 → 19 | 0,4495 → 0,4554 | Pekistir → Tekrar |
| 70, 46 | 6 → 7 | 0,4249 → 0,4643 | Pekistir → Tekrar |

İkinci satırda sıçrama büyüktür, çünkü Δt = T_ideal = 7'de F = 1'e ulaşır. Bu T_ideal = 7 varsayımına bağlı bir sonuçtur.

---

## 9. Ön deney sonuçları (ayar seti, 30 tohum, ortalama ± std)

### 9.1 Eksik konu belirleme

Her tohum 5 profil × 10 konu = 50 konudur. Gerçek eksik konu oranı: P2 %100, P3 %100, P4 yaklaşık %83, P1 ve P5 %0.

**Protokol 1: yalnızca karar verilen konular**

| Yöntem | Precision | Recall | F1 | FPR | Kapsam |
|---|---|---|---|---|---|
| M1 Naive (C/N < 0,5) | 0,942 ± 0,055 | 0,484 ± 0,061 | 0,638 ± 0,058 | 0,040 | 1,00 |
| M2 Yalnız Bayes | 0,942 ± 0,055 | 0,484 ± 0,061 | 0,638 ± 0,058 | 0,040 | 1,00 |
| M4 Bayes + K1 | 0,943 ± 0,059 | 0,495 ± 0,015 | 0,649 ± 0,021 | 0,032 | 0,80 |
| M6 Tam (Eksik veya D ≥ 0,45) | 0,970 ± 0,031 | 0,997 ± 0,013 | 0,983 ± 0,019 | 0,032 | 0,80 |

**Protokol 2: karar verilmeyen konu = "müdahale yok"**

| Yöntem | Precision | Recall | F1 | FPR | Kapsam |
|---|---|---|---|---|---|
| M4 Bayes + K1 | 0,943 ± 0,059 | 0,350 ± 0,020 | 0,510 ± 0,026 | 0,030 | 0,80 |
| M6 Tam | 0,970 ± 0,031 | 0,705 ± 0,039 | 0,816 ± 0,031 | 0,030 | 0,80 |

(M1 ve M2 için iki protokol aynıdır.)

**Yorum:**

- M1 ve M2 sınıflandırmada birebir aynıdır (5. bölümdeki denklik).
- M4 ve M6, P4'te hiç karar vermez (K1). Bu yüzden Protokol 2'de Recall düşer. Kapsam her zaman birlikte raporlanmalıdır.
- M6'nın yüksek Recall'u büyük ölçüde P3 profilinden gelir (3 yöntem P3'te 0/300, M6 300/300 yakalar). P3'te Δt ≥ 30 gün olduğundan F = 1 ve R ≈ 0,2 olur, D neredeyse her zaman 0,45'in üstünde kalır. **Veri üretici ve algoritma aynı üstel unutma ailesini kullandığından bu sonuç bağımsız bir üstünlük kanıtı değildir.** Güç yasası ile üretilmiş veride çapraz test planlanmıştır.
- P5'te üç yöntemde de 19 yanlış pozitif vardır (kümülatif başarının geç güncellenmesi). Gerçek testi, zaman içinde adım adım simülasyon gerektirir (henüz yapılmadı).

### 9.2 Sıralama kalitesi

İki referans ayrı raporlanır. **A:** 1 − θ_etkin. **B:** (1 − θ_etkin) × W_exam. W_exam yalnızca M6'da bulunduğundan B referansı tanım gereği M6'yı kayırır.

| Yöntem | P@3 (A) | NDCG@5 (A) | Spearman (A) | P@3 (B) | NDCG@5 (B) | Spearman (B) |
|---|---|---|---|---|---|---|
| M0 Rastgele | 0,298 | 0,894 | −0,014 | 0,316 | 0,737 | −0,005 |
| M1 Naive | 0,498 | 0,944 | 0,329 | 0,362 | 0,767 | 0,121 |
| M2 Bayes | 0,504 | 0,945 | 0,339 | 0,367 | 0,773 | 0,135 |
| M3 Bayes + γ bonusu | 0,502 | 0,945 | 0,336 | 0,367 | 0,774 | 0,132 |
| M5 D skoru | 0,593 | 0,970 | 0,590 | 0,402 | 0,791 | 0,216 |
| M6 P skoru (tam) | 0,438 | 0,931 | 0,284 | 0,824 | 0,980 | 0,897 |

Rastgele sıralama beklenen değerleri (P@3 ≈ 0,30, Spearman ≈ 0) verdiğinden ölçüm doğrulanmıştır.

NDCG@5, referans skorunu (A veya B) kazanç olarak kullanır. Referans A'da konuların çoğunun kazancı birbirine yakın olduğundan rastgele sıralama bile 0,894 alır. Bu yüzden NDCG@5'in ayırt ediciliği düşüktür ve yöntemler arası karşılaştırma P@3 ile Spearman üzerinden yapılmıştır. NDCG@5 değerleri tamlık için verilmiştir (`siralama_ayar.csv`), yöntem sırası P@3 ve Spearman ile aynı yöndedir.

**Eşleştirilmiş fark (aynı tohumlar, %95 GA):**

| Karşılaştırma | Metrik | Fark (A) | Sonuç (A) | Fark (B) | Sonuç (B) |
|---|---|---|---|---|---|
| M2 − M1 (Bayes) | P@3 | +0,007 | belirsiz | +0,004 | belirsiz |
| M2 − M1 (Bayes) | Spearman | +0,009 | tutarlı (çok küçük) | +0,014 | tutarlı (çok küçük) |
| M3 − M2 (γ bonusu) | P@3 | −0,002 | belirsiz | 0,000 | belirsiz |
| M3 − M2 (γ bonusu) | Spearman | −0,003 | belirsiz | −0,003 | belirsiz |
| M5 − M2 (unutma + sıklık) | P@3 | +0,089 | tutarlı | +0,036 | belirsiz |
| M5 − M2 (unutma + sıklık) | Spearman | +0,252 | tutarlı | +0,082 | tutarlı |
| M6 − M5 (W_exam + bonus) | P@3 | −0,156 | tutarlı (kötüleşme) | +0,422 | tutarlı (iyileşme) |
| M6 − M5 (W_exam + bonus) | Spearman | −0,307 | tutarlı (kötüleşme) | +0,681 | tutarlı (iyileşme) |

**Yorum:**

- **Unutma ve çalışma sıklığı bileşenleri** (D skoru) saf aciliyet sıralamasına belirgin katkı sağlıyor.
- **Bayes düzeltmesinin** sıralamaya katkısı istatistiksel olarak tutarlı ama pratikte çok küçük (Spearman +0,009 / +0,014). Beklenen etkisi en çok P4'te görülür.
- **γ keşif bonusunun** bu veri dağılımında ölçülebilir bir katkısı gözlenmedi. N ≥ 30 olan profillerde γ ≈ 1 olduğundan bonus neredeyse sabittir. Daha karma soru sayısı dağılımlarıyla yeniden sınanmalıdır.
- **W_exam ve bonusun etkisi referansa bağlıdır.** Saf aciliyet referansında M6 kötüleşir, sınav ağırlıklı referansta iyileşir. Bu, D (eksiklik) ile P (öncelik) arasındaki ayrımın ölçümdeki karşılığıdır. B referansındaki iyileşme tanım gereği beklenir ve bağımsız üstünlük kanıtı değildir.
- Eşleştirilmiş farklar için çoklu karşılaştırma düzeltmesi yapılmamıştır (32 karşılaştırma). Sınırda çıkan sonuçlar (örneğin Bayes Spearman GA alt sınırı 0,001) güçlü kanıt olarak okunmamalıdır.

---

### 9.3 Duyarlılık analizi

**Yöntem.** Tek parametreli (OAT) analiz: her seferinde bir ayar değişir, diğerleri varsayılanda kalır. Aynı 30 ayar tohumu ve 5 profil kullanılmıştır. Değerler tam model (M6) içindir. Sınıflandırmada Recall (Prot. 2) Protokol 2'yi (karar verilmeyen konu = müdahale yok), Recall (Prot. 1) Protokol 1'i (yalnızca karar verilen konular) ifade eder. Precision, F1 ve FPR Protokol 2 değerleridir. F1 değerlerinin tohumlar arası standart sapması yaklaşık 0,03'tür (w_a = 0,60 ve 0,70'te 0,04–0,05), bu nedenle 0,03'ten küçük F1 farkları anlamlı sayılmamalıdır. Varsayılan ayar satırı, önceki M6 sonuçlarıyla birebir aynı çıkmıştır (doğrulama).

**Sınıflandırma**

| Ayar | Precision | Recall (Prot. 2) | Recall (Prot. 1) | F1 | FPR |
|---|---|---|---|---|---|
| λ = 0,00 | 0,943 | 0,350 | 0,495 | 0,510 | 0,030 |
| λ = 0,03 | 0,970 | 0,691 | 0,977 | 0,806 | 0,030 |
| **λ = 0,05 (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| λ = 0,08 | 0,966 | 0,707 | 0,998 | 0,815 | 0,034 |
| λ = 0,12 | 0,951 | 0,707 | 0,998 | 0,810 | 0,050 |
| **w = 0,50 / 0,30 / 0,20 (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| w = 0,60 / 0,20 / 0,20 | 0,966 | 0,648 | 0,915 | 0,774 | 0,031 |
| w = 0,40 / 0,40 / 0,20 | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| w = 0,40 / 0,30 / 0,30 | 0,969 | 0,707 | 0,998 | 0,817 | 0,031 |
| w = 0,34 / 0,33 / 0,33 | 0,966 | 0,707 | 0,998 | 0,815 | 0,034 |
| w = 0,70 / 0,20 / 0,10 | 0,952 | 0,425 | 0,600 | 0,586 | 0,030 |
| w = 0,30 / 0,50 / 0,20 | 0,970 | 0,704 | 0,995 | 0,815 | 0,030 |
| StatusThresh = 0,45 | 0,994 | 0,697 | 0,985 | 0,819 | 0,006 |
| **StatusThresh = 0,50 (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| StatusThresh = 0,55 | 0,862 | 0,707 | 0,998 | 0,775 | 0,153 |
| DefThresh = 0,40 | 0,966 | 0,707 | 0,998 | 0,815 | 0,034 |
| **DefThresh = 0,45 (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| DefThresh = 0,50 | 0,970 | 0,691 | 0,977 | 0,806 | 0,030 |
| DefThresh = 0,55 | 0,960 | 0,535 | 0,755 | 0,685 | 0,030 |
| Gerçek eşik = 0,45 | 0,970 | 0,717 | 0,997 | 0,824 | 0,029 |
| **Gerçek eşik = 0,50 (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |
| Gerçek eşik = 0,55 | 0,970 | 0,685 | 0,981 | 0,803 | 0,031 |
| T_ideal = 2 gün | 0,844 | 0,707 | 0,998 | 0,768 | 0,175 |
| T_ideal = 4 gün | 0,955 | 0,707 | 0,998 | 0,812 | 0,045 |
| **T_ideal = 7 gün (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 | 0,030 |

StatusThresh, DefThresh ve gerçek eşik değiştiğinde sıralama değişmez (bu eşikler P skorunu etkilemez).

**Sıralama (P skoru)**

ρ D ve ρ P, ilgili skorun varsayılan ayardaki sıralamayla Spearman korelasyonudur. Top-3, ilk üç konunun varsayılan ayarla örtüşme oranıdır.

| Ayar | P@3 (A) | Sp (A) | P@3 (B) | Sp (B) | ρ D | ρ P | Top-3 |
|---|---|---|---|---|---|---|---|
| λ = 0,00 | 0,424 | 0,256 | 0,824 | 0,898 | 0,923 | 0,971 | 0,920 |
| λ = 0,03 | 0,431 | 0,281 | 0,833 | 0,900 | 0,989 | 0,995 | 0,982 |
| **λ = 0,05 (varsayılan)** | 0,438 | 0,284 | 0,824 | 0,897 | 1,000 | 1,000 | 1,000 |
| λ = 0,08 | 0,440 | 0,285 | 0,824 | 0,894 | 0,984 | 0,994 | 0,984 |
| λ = 0,12 | 0,436 | 0,280 | 0,813 | 0,891 | 0,970 | 0,989 | 0,969 |
| w = 0,60 / 0,20 / 0,20 | 0,427 | 0,263 | 0,829 | 0,900 | 0,963 | 0,984 | 0,958 |
| w = 0,40 / 0,40 / 0,20 | 0,440 | 0,294 | 0,809 | 0,886 | 0,964 | 0,982 | 0,944 |
| w = 0,40 / 0,30 / 0,30 | 0,440 | 0,300 | 0,807 | 0,876 | 0,963 | 0,977 | 0,944 |
| w = 0,34 / 0,33 / 0,33 | 0,440 | 0,311 | 0,796 | 0,864 | 0,939 | 0,963 | 0,927 |
| w = 0,70 / 0,20 / 0,10 | 0,427 | 0,241 | 0,818 | 0,897 | 0,882 | 0,950 | 0,893 |
| w = 0,30 / 0,50 / 0,20 | 0,433 | 0,315 | 0,796 | 0,864 | 0,911 | 0,960 | 0,924 |
| T_ideal = 2 gün | 0,416 | 0,241 | 0,831 | 0,900 | 0,906 | 0,959 | 0,918 |
| T_ideal = 4 gün | 0,438 | 0,283 | 0,822 | 0,896 | 0,964 | 0,981 | 0,956 |

**Bayes düzeltmesinin etiket etkisi** (M1: C/N < t, M2: (C + 2)/(N + 4) < t; 5 profil, gerçek eşik 0,50)

| t | Yöntem | Precision | Recall | F1 | FPR | M1 ve M2 etiketi farklı konu |
|---|---|---|---|---|---|---|
| 0,45 | M1 | 0,975 | 0,475 | 0,636 | 0,017 | 1 / 1500 |
| 0,45 | M2 | 0,975 | 0,474 | 0,635 | 0,017 | |
| 0,50 | M1 | 0,942 | 0,484 | 0,638 | 0,040 | 0 / 1500 |
| 0,50 | M2 | 0,942 | 0,484 | 0,638 | 0,040 | |
| 0,55 | M1 | 0,806 | 0,532 | 0,639 | 0,171 | 1 / 1500 |
| 0,55 | M2 | 0,804 | 0,532 | 0,638 | 0,172 | |

**N_min duyarlılığı** (ek karma örneklem profili; 30 tohum × 10 konu = 300 konu, sayılar havuzlanmış, Protokol 2; gerçek eksik konu 157/300)

| N_min | TP | FP | FN | TN | Precision | Recall | F1 | FPR | Kapsam |
|---|---|---|---|---|---|---|---|---|---|
| 3 | 122 | 31 | 35 | 112 | 0,797 | 0,777 | 0,787 | 0,217 | 1,00 |
| 5 (varsayılan) | 113 | 26 | 44 | 117 | 0,813 | 0,720 | 0,764 | 0,182 | 0,91 |
| 8 | 95 | 20 | 62 | 123 | 0,826 | 0,605 | 0,699 | 0,140 | 0,79 |
| 10 | 84 | 19 | 73 | 124 | 0,816 | 0,535 | 0,646 | 0,133 | 0,71 |

**Bulgular:**

- **Unutma hızı (λ).** λ = 0 yapıldığında tam model unutmasız M4'e iner (Precision 0,943, Recall 0,350, F1 0,510 değerleri M4 ile aynıdır). Unutma bileşeni, P3 profilindeki başarılı ama unutulmuş konuların yakalanması için gereklidir (λ = 0 iken bu konularda D skoru 0,45 eşiğine ulaşamaz). λ ≥ 0,05'te sonuç doygundur, λ = 0,03'te bile Recall (Prot. 1) 0,977'dir. λ büyüdükçe FPR artar (0,030 → 0,050). Sıralamaya katkısı küçüktür (λ = 0 ile varsayılan arasında P@3 (A) 0,424 → 0,438, Sp (A) 0,256 → 0,284) ve sıralama λ'ya dayanıklıdır (ρ P ≥ 0,971, Top-3 ≥ 0,92). λ = 0 iken R sabit 1 olur ama F hâlâ Δt'ye bağlıdır. Bölüm 9.2'deki M5 − M2 farkının ne kadarının R'den, ne kadarının F'den geldiği henüz ayrıştırılmamıştır.
- **Ağırlıklar.** Sınıflandırma w_a ≤ 0,50 için kararlıdır (F1 0,815–0,817). w_a = 0,60'ta düşer (F1 0,774, Recall (Prot. 1) 0,915) ve w_a = 0,70'te çöker (F1 0,586, Recall (Prot. 1) 0,600). Neden: P3 profilindeki konuların D değerleri DefThresh = 0,45'e yakındır (örnek bir öğrencide 0,48–0,59). w_a büyüdükçe D bu eşiğin altına iner ve "Tekrar" kararı kaybolur. Varsayılan ağırlıklar kararlı bölgededir ama düşüşün başladığı noktaya (w_a = 0,60) yalnızca 0,10 uzaklıktadır. Sıralama ağırlıklara dayanıklıdır (ρ P ≥ 0,950, Top-3 ≥ 0,893). w_a azaldıkça referans A'daki Spearman artar (0,284 → 0,311), referans B'dekiler azalır (0,897 → 0,864). İki referans bu açıdan zıt yönde davranır.
- **Durum eşiği (StatusThresh).** Eşik yükseldikçe yanlış alarm artar: FPR 0,006 → 0,030 → 0,153 ve Precision 0,994 → 0,970 → 0,862. Recall neredeyse sabittir. F1'in 0,45 ve 0,50 arasındaki farkı (0,819 ve 0,816) standart sapma içindedir.
- **Tekrar eşiği (DefThresh).** 0,40–0,50 arasında kararlıdır (F1 0,806–0,816), 0,55'te çöker (Recall (Prot. 1) 0,755, F1 0,685). Nedeni yine P3'ün D değerlerinin eşiğe yakın olmasıdır. Varsayılan 0,45, çöküşe 0,10 uzaklıktadır.
- **Gerçek eksik eşiği.** Algoritmanın eşiği 0,50'de sabitken gerçek eşiği ±0,05 kaydırmak F1'i en çok 0,013 değiştirir (0,824 / 0,816 / 0,803). Bu duyarsızlığın bir nedeni, P2 ve P3'ün θ_etkin değerlerinin eşikten uzak olmasıdır (örnek öğrencilerde P2 0,16–0,33, P3 0,09–0,21), yani veri eşik civarında yoğunlaşmamıştır.
- **Ideal tekrar aralığı (T_ideal).** T_ideal küçüldükçe F daha erken doyar ve düzenli çalışan P1 öğrencilerine bile "Tekrar" önerilir: T_ideal = 7 → 4 → 2 için FPR 0,030 → 0,045 → 0,175, Precision 0,970 → 0,955 → 0,844. Rapor T_ideal ∈ [2, 7] aralığını verdiğinden T_ideal = 2 geçerli bir değerdir. Bu durum, T_ideal = 7 varsayımına dayanan sonuçların bir sınırlılığıdır. Uygulamada T_ideal konu bazında öğrencinin çalışma ritmine uygun seçilmelidir.
- **Bayes düzeltmesinin etiket etkisi.** Eşik 0,50 olduğunda M1 ve M2 etiketleri aynıdır (0/1500). Eşik 0,45 ve 0,55 olduğunda bile 1500 konunun yalnızca 1'inde ayrışırlar. Bunun nedeni bu verideki soru sayılarının ya çok küçük (N ≤ 3) ya da büyük (N ≥ 30) olmasıdır. Bayes'in etiket etkisi orta örneklemde (N = 4–29) beklenir ve henüz sınanmamıştır.
- **N_min.** N_min arttıkça Kapsam 1,00 → 0,71, Recall 0,777 → 0,535 ve FPR 0,217 → 0,133 olur. Precision neredeyse sabittir (0,797 → 0,816). Protokol 2'de karar verilmeyen konu "müdahale yok" sayıldığından bu ölçüt küçük N_min'i yapısal olarak kayırır. Sonuç, kararlı bir optimum değil bir **kapsam ve yanlış alarm ödünleşimidir**. N_min = 5, bu ödünleşimin orta noktasıdır. Ek profilde 300 konu havuzlandığından sayılar ±0,03–0,05 düzeyinde sapabilir (güven aralığı hesaplanmamıştır).

**Genel özet.** (a) Öneri sıralaması incelenen tüm ayarlara karşı dayanıklıdır. (b) Sınıflandırmadaki yüksek Recall büyük ölçüde P3 profilinin D değerlerinin 0,45 eşiğine yakınlığına bağlıdır ve w_a, DefThresh ile λ'ya karşı uçurum biçiminde duyarlıdır. (c) Yanlış alarm oranını esas olarak StatusThresh ve T_ideal belirler. Analiz tek parametrelidir, parametre etkileşimleri (örneğin w_a ile DefThresh birlikte) incelenmemiştir.

### 9.4 F bileşeninin alternatifi: F_seans

**Yöntem.** Raporda (5.3) R ve F'nin ikisinin de Δt'ye bağlı olması model kısıtı olarak belirtilmiş ve F'nin son 14 gündeki oturum sayısından türetilmesi önerilmişti. Üç varyant karşılaştırıldı: **F aralık** = min(1, Δt / 7) (varsayılan), **F seans** = 1 − min(1, S_14 / 4) ve referans olarak **F yok** (w_f = 0). Tam model (M6), aynı 30 ayar tohumu ve 5 profil. Precision, F1 ve FPR Protokol 2'dir. Komut: `dotnet run --project src/Simulation -- fseans ayar`.

| Varyant | Precision | Recall (Prot. 2) | Recall (Prot. 1) | F1 | FPR | P@3 (A) | Sp (A) | P@3 (B) | Sp (B) |
|---|---|---|---|---|---|---|---|---|---|
| **F aralık (varsayılan)** | 0,970 | 0,705 | 0,997 | 0,816 ± 0,031 | 0,030 | 0,438 | 0,284 | 0,824 | 0,897 |
| F seans (S_14 / 4) | 0,970 | 0,704 | 0,995 | 0,815 ± 0,030 | 0,030 | 0,418 | 0,222 | 0,813 | 0,891 |
| F yok (w_f = 0) | 0,944 | 0,354 | 0,500 | 0,514 ± 0,028 | 0,030 | 0,429 | 0,241 | 0,804 | 0,892 |

**Profil bazında müdahale** (havuzlanmış, profil başına 300 konu; müdahale / FP / FN):

| Varyant | P1 | P2 | P3 | P4 | P5 |
|---|---|---|---|---|---|
| F aralık | 0 / 0 / 0 | 298 / 0 / 2 | 300 / 0 / 0 | 0 / 0 / 250 | 19 / 19 / 0 |
| F seans | 0 / 0 / 0 | 297 / 0 / 3 | 300 / 0 / 0 | 0 / 0 / 250 | 19 / 19 / 0 |
| F yok | 0 / 0 / 0 | 297 / 0 / 3 | 3 / 0 / 297 | 0 / 0 / 250 | 19 / 19 / 0 |

**Eşleştirilmiş fark (varyant − F aralık, %95 GA):**

| Karşılaştırma | F1 | Recall | Sp (A) | Sp (B) | P@3 (A) |
|---|---|---|---|---|---|
| F seans − F aralık | −0,001 (belirsiz) | −0,001 (belirsiz) | −0,062 [−0,083; −0,042] (tutarlı kötüleşme) | −0,006 (belirsiz) | −0,020 (belirsiz) |
| F yok − F aralık | −0,302 (tutarlı) | −0,352 (tutarlı) | −0,043 (tutarlı) | −0,005 (belirsiz) | −0,009 (belirsiz) |

**Yorum:**

- **Sınıflandırmada F seans ile F aralık arasında fark yoktur.** P3'te S_14 = 0 ve Δt ≥ 30 olduğundan iki tanım da F = 1 verir. P1 ve P5'te F seans daha küçüktür ama bu profillerde zaten Tekrar kararı yoktur. P5'teki 19 yanlış alarm D'den değil Durum = Eksik'ten gelir (kümülatif başarının geç güncellenmesi), bu yüzden F tanımından etkilenmez.
- **Sıralamada F seans saf aciliyet referansında (A) tutarlı biçimde kötüdür** (Spearman −0,062). Bunun nedeni veri üreticisidir: S_14 θ'dan bağımsız üretilir ve gerçek eksik etiketi yalnızca θ, λ_üretici ve Δt'ye bağlıdır. F aralık Δt üzerinden gerçek etiketle ilişkilidir, F seans ise etiketle ilişkisiz bir değişkene bakar. **Bu sonuç F seansın kötü bir tanım olduğunu göstermez**, yalnızca bu sentetik veride oturum sıklığının bilgi düzeyine etkisinin modellenmediğini gösterir. Adil bir karşılaştırma, oturum sıklığının unutma hızını etkilediği bir üretici gerektirir (açık iş).
- **F yok:** w_f = 0 yapıldığında P3'teki unutulmuş konuların neredeyse hepsi kaçırılır (300 yerine 3 müdahale) ve F1 0,816'dan 0,514'e düşer. λ = 0 (R yok) ile de benzer çöküş görülmüştü (bölüm 9.3, F1 0,510). Yani DefThresh = 0,45 iken P3'ün yakalanması **hem R'ye hem F'ye** bağlıdır. Not: bir bileşen kapatıldığında D'nin ölçeği küçülür, sabit eşikle yapılan bu karşılaştırma bileşenin bilgi katkısını ölçek etkisinden ayırmaz.
- **Karar:** Varsayılan F aralık olarak bırakılmıştır. F seans kodda `FrequencyMode.Sessions` ile seçilebilir ve gerçek uygulama verisinde (oturum kayıtları) yeniden sınanmalıdır.

### 9.5 Politika kural uyumu

**Yöntem.** Rapor 7.1 Hedef 2'deki ölçüt: algoritmanın kararlarının uzman kurallarıyla örtüşme oranı. Uzman kuralları algoritmanın S, D, P skorlarını **kullanmaz**, yalnızca ham gözlemlere (N, C/N, Δt, W_exam) dayanır. Eşikler Ekim 2026 öneri raporundaki uzman kural setinden alınmıştır (bölüm 6, madde 11). Karşılaştırılan yöntemler: M1 Naive (C/N < 0,5 ise Acil Konu Tekrarı, değilse Pekiştir; sıralama 1 − C/N), M6 Tam (F aralık) ve M6 Tam (F seans). Komut: `dotnet run --project src/Simulation -- politika ayar`.

**Eylem kuralları**

| Kural | Koşul → beklenen eylem | Veri | Konu | M1 Naive | M6 (F aralık) | M6 (F seans) |
|---|---|---|---|---|---|---|
| U1 (K1) | N < 5 → Seviye Tespit | Ana 5 profil | 300 | %0 | %100 | %100 |
| U2 (K2) | N ≥ 5, C/N < 0,50 → Acil Konu Tekrarı | Ana 5 profil | 316 | %100 | %100 | %100 |
| U3 (K3) | N ≥ 5, C/N ≥ 0,70, Δt > 10 → Tekrar | Ana 5 profil | 283 | %0 | %100 | %100 |
| U4 (K4) | N ≥ 5, C/N ≥ 0,70, Δt ≤ 3 → Pekiştir | Ana 5 profil | 131 | %100 | %100 | %100 |
| U1 (K1) | N < 5 → Seviye Tespit | EK karma | 28 | %0 | %100 | %100 |
| U2 (K2) | N ≥ 5, C/N < 0,50 → Acil Konu Tekrarı | EK karma | 60 | %100 | %100 | %100 |
| U3 (K3) | N ≥ 5, C/N ≥ 0,70, Δt > 10 → Tekrar | EK karma | 39 | %0 | **%53,8** (21/39) | **%2,6** (1/39) |
| U4 (K4) | N ≥ 5, C/N ≥ 0,70, Δt ≤ 3 → Pekiştir | EK karma | 32 | %100 | %100 | %100 |

Ana profillerde 1500 konunun 1030'u, EK karma profilde 300 konunun 159'u bir kurala girer. Kalanlar için (0,50 ≤ C/N < 0,70 ya da C/N ≥ 0,70 ve 4 ≤ Δt ≤ 10) uzman kuralı tanımlı değildir.

**Sıralama kuralları** (karma öğrenciler, 30 öğrenci; bölüm 6, madde 12)

| Kural | Tanım | Sayım | M1 Naive | M6 (F aralık) | M6 (F seans) |
|---|---|---|---|---|---|
| S1 (K2 önceliği) | W_exam ≥ 2,0 olan eksik konu, her taze başarılı konunun üstünde | 30 çift | %100 | %100 | %100 |
| S2 (K4) | Taze başarılı konu ilk 3'e girmez | 26 konu | %100 | %100 | %100 |

**Yorum:**

- **Ana profillerde M6 tüm kurallara %100 uyar.** Bu beklenen bir sonuçtur, çünkü profiller kurallar düşünülerek tasarlanmıştır (P3 Δt ≥ 30, P1 ve P5 Δt ≤ 5). Rapordaki uyarı geçerlidir: **yüksek kural uyumu bağımsız bir başarı kanıtı değildir**, tanımlı politika ile iç tutarlılığı gösterir.
- **M1 Naive U1 ve U3'e hiç uyamaz** (%0), çünkü teşhis ve tekrar eylemi yoktur. K1 ve K3, naive yöntemin ifade edemediği iki politikadır.
- **Gerçek bir uyumsuzluk bulundu: U3 (EK karma profil, %53,8).** Uzman kuralı başarılı bir konuya 10 günden sonra Tekrar önerir. Algoritmada ise Tekrar'ın başladığı gün başarıya bağlıdır, çünkü D toplamsaldır ve yüksek başarı (1 − S) terimini küçültür. Varsayılan ayarlarda (λ = 0,05, T_ideal = 7, DefThresh = 0,45) Tekrar'ın başladığı gün yaklaşık olarak:

  | S | 0,70 | 0,75 | 0,80 | 0,85 | 0,90 | 0,95 | 1,00 |
  |---|---|---|---|---|---|---|---|
  | Tekrar başlangıcı (Δt, gün) | 9 | 11 | 14 | 18 | 22 | 28 | 36 |

  İhlal örnekleri: N = 25, C = 25, Δt = 14 → Pekiştir; N = 30, C = 27, Δt = 11 → Pekiştir. Ana profillerde bu görünmez, çünkü orada başarılı konuların Δt'si ya ≤ 5 (P1, P5) ya da ≥ 30'dur (P3). EK profil Δt'yi 1–14 arasında yaydığı için uyumsuzluğu ortaya çıkarmıştır.
- **Bu bir hata değil, bir tasarım kararıdır** ve danışmanla tartışılmalıdır. Algoritmanın davranışı "çok iyi öğrenilmiş konu daha geç tekrar edilir" biçiminde savunulabilir, ancak tek bir λ kullanıldığı için bu davranış unutma modelinden değil toplamsal D'nin yapısından gelmektedir. Seçenekler: (a) davranışı olduğu gibi kabul edip uzman kuralını başarıya bağlı aralıklı tekrar olarak güncellemek, (b) K3'e "S ≥ 0,70 ve Δt > T_tekrar ise Tekrar" biçiminde ayrı bir koşul eklemek, (c) λ'yı başarıya bağlı yapmak.
- **F seans bu uyumsuzluğu büyütür** (%2,6), çünkü EK profilde Δt ≤ 14 olan konularda S_14 ≥ 1'dir ve F seans F aralıktan küçüktür.
- **Sıralama kuralları ayırt edici değildir:** naive dahil tüm yöntemler %100 uyar ve örneklem küçüktür (30 çift, 26 konu). Ağır eksik konular (C/N < 0,5) ile taze başarılı konular (C/N ≥ 0,7) zaten çok farklı skorlar aldığı için bu kurallar yöntemleri ayırmaz.

---

## 10. Sınırlılıklar

1. **Sentetik veri, geliştirilen yöntemin tanımlı koşullar altındaki davranışını doğrular. Gerçek öğrencilerin öğrenme başarısını artırdığını kanıtlamaz.**
2. Gerçek etiket ve algoritma aynı üstel unutma ailesine dayanır. Bağımsızlığı artırmak için güç yasası ile çapraz test yapılacaktır.
3. Sıralama referansları (A ve B) algoritmanın mantığına yakındır. Algoritma formülünden türemeyen bağımsız bir referans (örneğin beklenen puan kazancı) için danışmanla görüşülecektir.
4. P5 (dinamik gelişim) tek bir anlık görüntü ile değerlendirilmiştir. Adaptasyon gecikmesi zaman içinde adım adım simülasyonla ölçülecektir.
5. Profil parametreleri (özellikle P4'ün θ aralığı ve W_exam üretimi) modelleme varsayımlarıdır.
6. Tüm sonuçlar ayar setindedir. Nihai değerlendirme için test seti ayrı tutulmaktadır.
7. Duyarlılık analizi tek parametrelidir. Parametre etkileşimleri incelenmemiştir. N_min analizi raporda olmayan tek bir ek profile ve havuzlanmış 300 konuya dayanır.
8. Sınıflandırmadaki yüksek Recall, P3 profilinin D değerlerinin DefThresh'e yakınlığına bağlıdır. w_a ≥ 0,60 veya DefThresh ≥ 0,55 olduğunda bu sonuç çöker.
9. Sentetik veride S_14, θ'dan bağımsız üretilir. Bu yüzden F seans ile F aralık karşılaştırması (bölüm 9.4) F seansın aleyhinedir ve gerçek veride tekrarlanmalıdır.
10. Politika kural uyumu (bölüm 9.5) iç tutarlılık ölçüsüdür, bağımsız başarı kanıtı değildir. Uzman kuralları da aynı yazar tarafından tanımlanmıştır ve sıralama kuralları küçük örneklemde ayırt edici değildir.

---

## 11. Açık işler (7–10. hafta)

- **Danışman kararı:** U3 uyumsuzluğu (bölüm 9.5). Çok başarılı konularda Tekrar'ın 10 gün yerine 14–36 günde başlaması kabul mü edilecek, yoksa K3'e ayrı bir koşul mu eklenecek?
- Oturum sıklığının unutma hızını etkilediği bir veri üreticisiyle F seans ve F aralık karşılaştırmasının tekrarlanması.
- Güç yasası ile üretilmiş veride çapraz test.
- Soru havuzu sürüm 1.0 hazırlandı (`docs/soru_havuzu.md`: 14 konu, 350 şablon tabanlı özgün soru, cevaplar bağımsız doğrulandı). Konu bazında sınav ağırlıkları (W_exam, şu an hepsi 1,5) danışmanla belirlenecek.
- Zaman içinde adım adım simülasyon (P5, adaptasyon gecikmesi).
- Sıralamadaki katkının R (unutma) ve F (çalışma aralığı) bileşenlerine ayrıştırılması (sınıflandırma için kısmen yapıldı: λ = 0 ve w_f = 0 ayrı ayrı P3'ü kaçırır, bölüm 9.3 ve 9.4). Ölçek etkisinden bağımsız ayrıştırma için eşik yeniden ayarlanarak tekrarlanmalı.
- Bayes düzeltmesinin etiket etkisinin orta örneklemde (N = 4–29) sınanması.
- Parametre etkileşimlerinin incelenmesi (örneğin w_a ile DefThresh).
- Test seti ile nihai değerlendirme (yalnızca ayarlar dondurulduktan sonra).
- Hesaplama süresi (100 / 500 / 1000 konu).
- Bağımsız referans konusunda danışman görüşü.
