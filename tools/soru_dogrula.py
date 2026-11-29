"""Soru havuzunun bagimsiz dogrulamasi.

C# uretecinden ayri olarak yazilmistir: her sorunun dogru cevabi, JSON'daki sablon
kimligi ve parametrelerden bu betikteki formullerle yeniden hesaplanir ve isaretli
dogru secenekle karsilastirilir. Ayrica yapisal kontroller yapilir.

Kullanim (cozum klasorunden):
    python tools/soru_dogrula.py
    python tools/soru_dogrula.py data/soru_havuzu.json
"""

import json
import math
import sys
from collections import Counter
from fractions import Fraction as F
from math import comb, factorial, perm

G = 10  # YKS'deki gibi g = 10 m/s^2


def i(p, k):
    """Parametreyi tamsayi olarak al (JSON'da sayi olarak tutulur)."""
    v = p[k]
    assert float(v).is_integer(), f"{k} tamsayi degil: {v}"
    return int(v)


def ondalik(p, k):
    """Ondalik parametreyi kesin kesir olarak al (0.25 -> 1/4)."""
    return F(str(p[k]))


def log_tam(x, b):
    """x = b^k ise k, degilse hata."""
    k = 0
    while x % b == 0 and x > 1:
        x //= b
        k += 1
    assert x == 1, "tam kuvvet degil"
    return k


def zar_toplam(s):
    return sum(1 for a in range(1, 7) for b in range(1, 7) if a + b == s)


# Her sablon icin dogru cevap: parametreler -> Fraction
CEVAP = {
    # ---- TYT Matematik ----
    "MAT-USLU-1": lambda p: F(i(p, "a") + i(p, "b") - i(p, "c")),
    "MAT-USLU-2": lambda p: F(i(p, "q") - i(p, "p")),
    "MAT-USLU-3": lambda p: F(i(p, "m") * i(p, "n") + i(p, "k")),
    "MAT-USLU-4": lambda p: F(i(p, "q") - int(math.log2(i(p, "adet")))),
    "MAT-EBOB-1": lambda p: F(math.gcd(i(p, "a"), i(p, "b"))),
    "MAT-EBOB-2": lambda p: F(math.lcm(i(p, "a"), i(p, "b"))),
    "MAT-EBOB-3": lambda p: F(i(p, "a") * i(p, "b"), math.gcd(i(p, "a"), i(p, "b")) ** 2),
    "MAT-EBOB-4": lambda p: F(min(x for x in range(100, 1000)
                                  if x % i(p, "a") == i(p, "kalan") and x % i(p, "b") == i(p, "kalan"))),
    "MAT-DENK-1": lambda p: F(i(p, "c") - i(p, "b"), i(p, "a")),
    # a(x-b) + k = d x + e  ->  (a-d) x = e + a b - k
    "MAT-DENK-2": lambda p: F(i(p, "e") + i(p, "a") * i(p, "b") - i(p, "k"), i(p, "a") - i(p, "d")),
    # x/a + x/b = c  ->  x = c a b / (a + b)
    "MAT-DENK-3": lambda p: F(i(p, "c") * i(p, "a") * i(p, "b"), i(p, "a") + i(p, "b")),
    # kardes y, Ali k y: (k+1) y + 2 n = toplam
    "MAT-DENK-4": lambda p: i(p, "k") * F(i(p, "toplam") - 2 * i(p, "n"), i(p, "k") + 1),
    "MAT-YUZDE-1": lambda p: F(i(p, "a") * i(p, "p"), 100),
    "MAT-YUZDE-2": lambda p: F(i(p, "m") * (100 + i(p, "p")), 100),
    "MAT-YUZDE-3": lambda p: F((100 + i(p, "p")) * (100 - i(p, "q")), 100),
    "MAT-YUZDE-4": lambda p: F(i(p, "s") * 100, 100 + i(p, "p")),
    "MAT-OLAS-1": lambda p: F(comb(i(p, "n"), i(p, "k"))),
    "MAT-OLAS-2": lambda p: F(factorial(i(p, "g")) * factorial(i(p, "n") - i(p, "g") + 1)),
    "MAT-OLAS-3": lambda p: F(i(p, "a"), i(p, "a") + i(p, "b")),
    "MAT-OLAS-4": lambda p: F(i(p, "a"), i(p, "a") + i(p, "b")) * F(i(p, "a") - 1, i(p, "a") + i(p, "b") - 1),
    "MAT-OLAS-5": lambda p: F(zar_toplam(i(p, "s")), 36),
    # ---- AYT Matematik ----
    "MAT-LOG-1": lambda p: F(i(p, "k")),
    "MAT-LOG-2": lambda p: F(log_tam(i(p, "x") * i(p, "y"), i(p, "b"))),
    "MAT-LOG-3": lambda p: F(i(p, "b") ** i(p, "k")),
    "MAT-LOG-4": lambda p: F(i(p, "m") * i(p, "n")),
    "MAT-TUREV-1": lambda p: F(i(p, "a") * i(p, "n") * i(p, "x0") ** (i(p, "n") - 1)),
    "MAT-TUREV-2": lambda p: F(3 * i(p, "a") * i(p, "x0") ** 2 + 2 * i(p, "b") * i(p, "x0") + i(p, "c")),
    "MAT-TUREV-3": lambda p: F(2 * i(p, "a") * i(p, "x0") + i(p, "b")),
    "MAT-TUREV-4": lambda p: F(i(p, "a") * (i(p, "c") * i(p, "x0") + i(p, "d"))
                               + i(p, "c") * (i(p, "a") * i(p, "x0") + i(p, "b"))),
    # x^2 + b x + c: en kucuk deger f(-b/2)
    "MAT-TUREV-5": lambda p: (lambda b, c: F(-b, 2) ** 2 + b * F(-b, 2) + c)(i(p, "b"), i(p, "c")),
    "MAT-INT-1": lambda p: F(i(p, "a") * i(p, "k") ** 2, 2),
    "MAT-INT-2": lambda p: (lambda pp, q, b: F(q ** 3 + b * q ** 2 - pp ** 3 - b * pp ** 2))(i(p, "p"), i(p, "q"), i(p, "b")),
    "MAT-INT-3": lambda p: F(i(p, "a") * i(p, "k") ** 3, 3) + i(p, "c") * i(p, "k"),
    "MAT-INT-4": lambda p: F(i(p, "m") ** 3, 6),
    # ---- TYT Fizik ----
    "FIZ-HAREKET-1": lambda p: F(i(p, "v") * i(p, "t")),
    "FIZ-HAREKET-2": lambda p: F(i(p, "a") * i(p, "t") ** 2, 2),
    "FIZ-HAREKET-3": lambda p: F(i(p, "v0") + i(p, "a") * i(p, "t")),
    "FIZ-HAREKET-4": lambda p: F(G * i(p, "t") ** 2, 2),
    "FIZ-HAREKET-5": lambda p: F(math.isqrt(2 * i(p, "h") // G)),
    "FIZ-NEWTON-1": lambda p: F(i(p, "f"), i(p, "m")),
    "FIZ-NEWTON-2": lambda p: (F(i(p, "f")) - ondalik(p, "k") * i(p, "m") * G) / i(p, "m"),
    "FIZ-NEWTON-3": lambda p: i(p, "m2") * F(i(p, "f"), i(p, "m1") + i(p, "m2")),
    "FIZ-NEWTON-4": lambda p: F(i(p, "f1") - i(p, "f2"), i(p, "m")),
    "FIZ-ENERJI-1": lambda p: F(i(p, "f") * i(p, "d")),
    "FIZ-ENERJI-2": lambda p: F(i(p, "m") * i(p, "v") ** 2, 2),
    "FIZ-ENERJI-3": lambda p: F(math.isqrt(2 * G * i(p, "h"))),
    "FIZ-ENERJI-4": lambda p: F(i(p, "f") * i(p, "d"), i(p, "t")),
    "FIZ-ENERJI-5": lambda p: F(i(p, "m") * G * i(p, "h"), i(p, "t")),
    "FIZ-BASINC-1": lambda p: F(i(p, "f"), i(p, "a")),
    "FIZ-BASINC-2": lambda p: F(i(p, "d") * G * i(p, "h")),
    "FIZ-BASINC-3": lambda p: F(i(p, "p"), G * i(p, "h")),
    "FIZ-BASINC-4": lambda p: F(G * (i(p, "d1") * i(p, "h1") + i(p, "d2") * i(p, "h2"))),
    "FIZ-ELEKTRIK-1": lambda p: F(i(p, "v"), i(p, "r")),
    "FIZ-ELEKTRIK-2": lambda p: F(i(p, "v"), i(p, "r1") + i(p, "r2") + i(p, "r3")),
    "FIZ-ELEKTRIK-3": lambda p: 1 / (F(1, i(p, "r1")) + F(1, i(p, "r2"))),
    "FIZ-ELEKTRIK-4": lambda p: F(i(p, "i") ** 2 * i(p, "r") * i(p, "t")),
    "FIZ-ELEKTRIK-5": lambda p: i(p, "v") * (F(1, i(p, "r1")) + F(1, i(p, "r2"))),
    "FIZ-ISI-1": lambda p: i(p, "m") * ondalik(p, "c") * i(p, "dt"),
    "FIZ-ISI-2": lambda p: F(i(p, "m") * (i(p, "t2") - i(p, "t1"))),
    "FIZ-ISI-3": lambda p: F(i(p, "m1") * i(p, "t1") + i(p, "m2") * i(p, "t2"), i(p, "m1") + i(p, "m2")),
    "FIZ-ISI-4": lambda p: F(80 * i(p, "m") + i(p, "m") * i(p, "t")),
    "FIZ-ISI-5": lambda p: F(i(p, "q"), i(p, "m") * i(p, "dt")),
}

# Sablonun urettigi fiziksel olarak gecerli olmayan durumlari yakalamak icin ek kosullar.
KOSUL = {
    "FIZ-HAREKET-5": lambda p: 5 * (CEVAP["FIZ-HAREKET-5"](p)) ** 2 == i(p, "h"),
    "FIZ-ENERJI-3": lambda p: (CEVAP["FIZ-ENERJI-3"](p)) ** 2 == 2 * G * i(p, "h"),
}


def secenek_oku(s):
    """Secenek metnini kesin sayiya cevir: '12', '-5', '3/8', '2,5'."""
    s = s.strip()
    if "/" in s:
        a, b = s.split("/")
        return F(int(a), int(b))
    return F(s.replace(",", "."))


def main(yol):
    with open(yol, encoding="utf-8") as f:
        veri = json.load(f)

    sorular = veri["Questions"]
    konular = {t["Id"]: t for t in veri["Topics"]}
    hatalar = []

    # Yapisal kontroller
    idler = [q["Id"] for q in sorular]
    if len(set(idler)) != len(idler):
        hatalar.append("Tekrarlanan soru Id'si var.")
    metinler = Counter(q["Text"] for q in sorular)
    for m, n in metinler.items():
        if n > 1:
            hatalar.append(f"Ayni metin {n} kez: {m[:60]}...")

    harf_sayaci = Counter()
    for q in sorular:
        etiket = f"Soru {q['Id']} ({q['TemplateId']})"
        secenekler = [q["Option" + h] for h in "ABCDE"]
        if len(set(secenekler)) != 5:
            hatalar.append(f"{etiket}: secenekler tekil degil {secenekler}")
            continue
        if q["CorrectOption"] not in "ABCDE" or len(q["CorrectOption"]) != 1:
            hatalar.append(f"{etiket}: gecersiz dogru secenek {q['CorrectOption']}")
            continue
        if q["TopicId"] not in konular:
            hatalar.append(f"{etiket}: tanimsiz konu {q['TopicId']}")
        if q["Difficulty"] not in (1, 2, 3):
            hatalar.append(f"{etiket}: gecersiz zorluk {q['Difficulty']}")
        harf_sayaci[q["CorrectOption"]] += 1

        try:
            degerler = [secenek_oku(s) for s in secenekler]
        except Exception as e:  # noqa: BLE001
            hatalar.append(f"{etiket}: secenek okunamadi ({e})")
            continue
        if len(set(degerler)) != 5:
            hatalar.append(f"{etiket}: iki secenek ayni sayiyi gosteriyor {secenekler}")
        if degerler != sorted(degerler):
            hatalar.append(f"{etiket}: secenekler kucukten buyuge sirali degil")

        formul = CEVAP.get(q["TemplateId"])
        if formul is None:
            hatalar.append(f"{etiket}: betikte bu sablon icin formul yok")
            continue
        try:
            beklenen = formul(q["Parameters"])
            kosul = KOSUL.get(q["TemplateId"], lambda p: True)(q["Parameters"])
        except Exception as e:  # noqa: BLE001
            hatalar.append(f"{etiket}: yeniden hesaplanamadi ({e})")
            continue
        if not kosul:
            hatalar.append(f"{etiket}: parametreler sablon kosulunu saglamiyor")
        isaretli = degerler["ABCDE".index(q["CorrectOption"])]
        if isaretli != beklenen:
            hatalar.append(f"{etiket}: isaretli cevap {isaretli}, hesaplanan {beklenen}")
        elif degerler.count(beklenen) != 1:
            hatalar.append(f"{etiket}: dogru cevap birden fazla secenekte")

    sablon_sayisi = len({q["TemplateId"] for q in sorular})
    print(f"Dosya: {yol}")
    print(f"Konu: {len(konular)}, soru: {len(sorular)}, sablon: {sablon_sayisi}")
    print("Konu basina soru: " + ", ".join(
        f"{konular[k]['Code']}={n}" for k, n in sorted(Counter(q['TopicId'] for q in sorular).items())))
    print("Dogru secenek dagilimi: " + ", ".join(f"{h}={harf_sayaci[h]}" for h in "ABCDE"))
    if hatalar:
        print(f"\nHATA: {len(hatalar)} sorun bulundu.")
        for h in hatalar[:50]:
            print("  " + h)
        return 1
    print("\nTum cevaplar bagimsiz olarak yeniden hesaplandi: hata yok.")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1] if len(sys.argv) > 1 else "data/soru_havuzu.json"))
