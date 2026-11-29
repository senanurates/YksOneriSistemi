# Soru Havuzu (sürüm 1.0)

Sena Nur Ateş (230401055) · Danışman: Dr. Öğr. Üyesi Ali Murat Tiryaki

Rapor 3. bölümdeki "doğruluğu kontrol edilmiş soru havuzu" ve İP-4 için hazırlanan ilk sürüm. Dosya: `data/soru_havuzu.json`. Kod: `src/QuestionBank`.

---

## 1. Kapsam

3 ders, 14 konu, konu başına 25 soru, toplam **350 soru**. Sorular 5 seçenekli çoktan seçmelidir.

| Ders | Konu | Kod | Şablon | Zorluk 1 / 2 / 3 |
|---|---|---|---|---|
| TYT Matematik | Üslü Sayılar | `MAT-USLU` | 4 | 7 / 12 / 6 |
| TYT Matematik | EBOB ve EKOK | `MAT-EBOB` | 4 | 13 / 6 / 6 |
| TYT Matematik | Birinci Dereceden Denklemler | `MAT-DENK` | 4 | 7 / 12 / 6 |
| TYT Matematik | Yüzde ve Kâr-Zarar Problemleri | `MAT-YUZDE` | 4 | 7 / 12 / 6 |
| TYT Matematik | Permütasyon, Kombinasyon ve Olasılık | `MAT-OLAS` | 5 | 10 / 10 / 5 |
| AYT Matematik | Logaritma | `MAT-LOG` | 4 | 13 / 6 / 6 |
| AYT Matematik | Türev | `MAT-TUREV` | 5 | 5 / 10 / 10 |
| AYT Matematik | İntegral | `MAT-INT` | 4 | 7 / 12 / 6 |
| TYT Fizik | Doğrusal Hareket | `FIZ-HAREKET` | 5 | 5 / 15 / 5 |
| TYT Fizik | Newton'un Hareket Yasaları | `FIZ-NEWTON` | 4 | 7 / 12 / 6 |
| TYT Fizik | İş, Güç ve Enerji | `FIZ-ENERJI` | 5 | 10 / 10 / 5 |
| TYT Fizik | Basınç | `FIZ-BASINC` | 4 | 13 / 6 / 6 |
| TYT Fizik | Elektrik Akımı ve Devreler | `FIZ-ELEKTRIK` | 5 | 5 / 15 / 5 |
| TYT Fizik | Isı ve Sıcaklık | `FIZ-ISI` | 5 | 10 / 10 / 5 |
| **Toplam** | **14 konu** | | **62** | **119 / 148 / 83** |

Zorluk: 1 = tek adımlı uygulama, 2 = iki adım veya kavram birleştirme, 3 = çok adımlı ya da tipik hataya açık soru. Zorluk şablon bazında atanmıştır, öğrenci verisiyle kalibre edilmemiştir.

## 2. Üretim yöntemi

Sorular **şablonla üretilmiş özgün sorulardır**. ÖSYM'nin çıkmış soruları telif kapsamında olduğu için kullanılmamıştır.

- Her konu için 4–5 şablon vardır (toplam 62). Şablon, rastgele seçilen parametrelerle soru metnini yazar ve doğru cevabı **kesin kesir aritmetiğiyle** hesaplar (kayan nokta yuvarlama hatası yoktur).
- Parametreler cevap "temiz" çıkacak biçimde seçilir (tamsayı ya da en fazla iki ondalık basamak). Fizik sorularında YKS'deki gibi g = 10 m/s² alınır.
- **Çeldiriciler** önce şablonun tanımladığı tipik öğrenci hatalarından gelir. Örnekler: kâr hesabında satış fiyatından yüzde düşmek, çarpım türevinde türevleri çarpmak, geri koymadan çekilişte olasılıkları bağımsız saymak. Yeterli tuzak yoksa doğru cevaba "yuvarlak" adımlarla uzaklaşan değerler eklenir (36 → adım 5, 300 → adım 50).
- Sayısal seçenekler küçükten büyüğe sıralanır. Doğru cevabın harfi, mümkün konumlar arasından havuzda en az kullanılan harf seçilerek dengelenir: A 71, B 70, C 70, D 70, E 69.
- Her soruda çözüm açıklaması (`Explanation`), şablon kimliği (`TemplateId`) ve parametreler (`Parameters`) saklanır.
- Üretim tohum ile tekrarlanabilir (tohum 2026). Aynı kod her zaman aynı dosyayı üretir.

## 3. Doğrulama

1. **Bağımsız yeniden hesaplama** (`tools/soru_dogrula.py`): C# üretecinden ayrı olarak Python'da yazılmıştır. Her sorunun doğru cevabını şablon kimliği ve parametrelerden kendi formülleriyle yeniden hesaplar ve işaretli seçenekle karşılaştırır. Ayrıca şunları denetler:
   - Seçeneklerin tekil ve sıralı olması.
   - Doğru cevabın tek bir seçenekte bulunması.
   - Metinlerin ve Id'lerin tekil olması.

   Sonuç: **350 sorunun 350'si doğrulandı, hata yok.** Betiğin hatayı yakaladığı, bir sorunun cevap anahtarı bilerek bozularak sınanmıştır.
2. **Birim testleri** (`tests/Core.Tests/QuestionBankTests.cs`, 12 test):
   - Konu ve soru sayıları.
   - Seçeneklerin tekilliği.
   - Harf dağılımı (her harf %15–25).
   - Her konuda en az iki zorluk düzeyi.
   - Tekrarlanabilirlik.
   - JSON gidiş-dönüş.
   - Kesir aritmetiği.
   - Depodaki JSON'un üreteç çıktısıyla aynı olması.
3. **Elle okuma:** Her şablondan en az bir soru metin, çeldirici ve çözüm açısından okunmuştur.

## 4. Veri modeli

JSON, rapor 6. bölümdeki şemaya karşılık gelir; uygulama ilk açılışta SQLite'a yükleyecektir.

| Kayıt | Alanlar |
|---|---|
| `Subjects` | Id, ExamType (TYT/AYT), Name |
| `Topics` | Id, SubjectId, Code, Name, ExamWeight, IdealIntervalDays |
| `Questions` | Id, TopicId, Text, OptionA–E, CorrectOption, Difficulty, Explanation, TemplateId, Parameters |

## 5. Komutlar

Çözüm klasöründen:

```
dotnet run --project src/Simulation -- soruhavuzu   # data/soru_havuzu.json dosyasını yeniden üretir
python tools/soru_dogrula.py                        # cevapları bağımsız olarak doğrular
dotnet test                                         # yapısal testler
```

Bir şablon değiştirilirse JSON yeniden üretilmeli ve doğrulama betiği çalıştırılmalıdır. Aksi hâlde `DepodakiJson_UreticiyleAyni` testi başarısız olur. Parametre adları değişirse `tools/soru_dogrula.py` içindeki formül de güncellenmelidir.

## 6. Sınırlılıklar

1. **ExamWeight (W_exam) tüm konularda 1,5'tir** (modelin varsayılan değeri). Konu bazında sınav ağırlıkları danışmanla belirlenecektir.
2. Sorular hesap ağırlıklıdır. Grafik yorumlama, şekilli geometri ve sözel kavram soruları yoktur. Rapordaki TYT Türkçe bu sürüme dahil edilmemiştir.
3. Aynı şablondan gelen sorular yapı olarak benzerdir. Çeşitlilik parametrelerden gelir.
4. Zorluk düzeyleri şablon tasarımına göre atanmıştır, öğrenci verisiyle doğrulanmamıştır.
5. Metinler dil ve üslup açısından bir öğretmen tarafından gözden geçirilmemiştir.
