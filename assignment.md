# Projekt ALM – Řazení teplot

Implementujte všech šest probraných řadicích algoritmů a porovnejte je na skutečných datech: 4,4 milionu naměřených teplot.

- Algoritmy: **Selection, Bubble, Insertion, Heap, Merge, Quick** – každý vlastní implementace.
- Žádné hotové řazení jazyka (`Array.Sort`, `List.Sort`, `OrderBy`, `sorted()`…). Smí se použít jen ke kontrole výsledku.
- Řadí se **celé záznamy podle teploty**, ne jen samotná čísla.
- Jazyk i rozhraní (konzole, GUI, web…) si zvolíte sami.

## Data

Denní maximální teploty z meteostanic po celém světě za rok 2023 – soubor `ghcn_tmax_2023.csv` (118 MB)

- 4 434 433 záznamů + řádek s hlavičkou, oddělovač `;`, kódování UTF-8.
- Sloupce: `station` (kód stanice), `date` (`yyyy-MM-dd`), `tmax` (°C, jedno desetinné místo).
- Soubor je seřazený podle data.

```
station;date;tmax
CAN05031320;2023-01-01;-5.0
CAN05043158;2023-01-01;-8.6
EZM00011487;2023-01-01;15.6
```

Pro menší testy se použije prvních N záznamů souboru.

K tomu seznam stanic `stanice.csv` (13 888 stanic, stejný formát):

- Sloupce: `station` (kód stanice), `nazev`, `zeme`, `lat`, `lon` (zeměpisná šířka a délka), `vyska` (m n. m.).

```
station;nazev;zeme;lat;lon;vyska
EZ000011464;MILESOVKA;Czech Republic;50.5544;13.9314;833.0
EZM00011406;CHEB;Czech Republic;50.0670;12.3830;490.0
```

Zdroj: NOAA, Global Historical Climatology Network – Daily (GHCN-Daily), https://www.ncei.noaa.gov/pub/data/ghcn/daily/ – vybrány hodnoty TMAX bez příznaku chyby kvality.

## Co program dělá

| Část | Co dělá |
|---|---|
| Načtení | načte prvních N záznamů ze souboru (N zadá uživatel nebo je v sadě testů) |
| Řazení | seřadí záznamy vybraným algoritmem podle teploty |
| Kontrola | ověří, že výsledek je opravdu seřazený |
| Měření | změří čas řazení (bez načítání souboru) |
| Počítání operací | spočítá porovnání a přesuny / prohození prvků |
| Limit | jeden běh (jeden algoritmus na jedné velikosti dat) trvá nejvýš **1 hodinu**, pak se přeruší |
| Odhad | u přerušeného řazení odhadne, kolik % je hotovo a jak dlouho by řazení ještě trvalo |
| Výsledky | ze seřazených dat vypíše:<br>• minimální a maximální teplotu – kdy a kde byla naměřena (název stanice a země)<br>• medián a průměr – u obou i nejbližší naměřenou hodnotu, kdy a kde byla naměřena |

## Měření

- Každý algoritmus na velikostech **5 000, 50 000, 500 000 a celém souboru**.
- Výsledky: algoritmus × velikost → čas, počet porovnání, počet přesunů (u přerušených odhad).
- Porovnejte naměřené hodnoty s časovou složitostí: odpovídá nárůst času při 10× větších datech tomu, co algoritmus slibuje?

## Přerušení a odhad

- Po hodině se řazení zastaví
- Ze znalosti algoritmu a toho, kde se řazení zastavilo, dopočítejte:
  - kolik % řazení je hotovo,
  - jak dlouho by řazení ještě trvalo.
- V README popište, jak jste odhad spočítali.

## Odevzdání

- Odkaz na Git repozitář, termín v Bakalářích.
- README: jazyk a verze, postup spuštění, **tabulka naměřených výsledků a jejich komentář**.
- Předvedení na hodině – bez něj se nehodnotí.