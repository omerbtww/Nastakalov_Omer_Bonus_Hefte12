# Bonus həftə 12 — Tələbə Siyahısı İdxalçısı

> AI dəstəyi ilə hazırlanmış öyrənmə nümunəsi. Tapşırıq müstəqil yerinə yetirilməlidir; təhvil verməzdən əvvəl kodu özün yoxla, başa düş və müəllimin qaydalarına əməl et.

## İşə salma

1. Visual Studio-da `StudentImporter.sln` faylını aç.
2. NuGet restore üçün internet bağlantısı lazımdır (Newtonsoft.Json 13.0.3).
3. Build → Build Solution, sonra F5. **Faylı yüklə** düyməsini bas.
4. Gözlənilən nəticə: 3 düzgün tələbə və 4 xətalı element.

## Texnologiyalar

- Windows Forms, .NET Framework 4.8, C# 7.3
- Newtonsoft.Json
- `StudentDto` xam məlumatı saxlayır; `Student` yoxlanmış məlumatı saxlayır.
- `int.TryParse` yaşı yoxlayır, `throw` uyğun exception atır.
- Daxili `try/catch` element xətasına baxmayaraq növbəti elementi oxuyur; xarici `try/catch` fayl/JSON xətasını idarə edir.
- `finally` hər halda statusu yeniləyir; `using` fayl oxuyucusunu bağlayır.
- `students.json` çıxış qovluğuna həmişə köçürülür.

## Məşqlər

- Yaşı 16 və 60 olan iki fərqli tələbə əlavə et: hər ikisi qəbul edilməlidir.
- E-poçtu təkrarla: `DuplicateEmailException` işləməlidir.
- Build etdikdən sonra çıxış qovluğundakı JSON-u müvəqqəti başqa ada dəyiş. EXE-ni işə salıb faylı yüklə: xəta mesajı çıxmalı və proqram açıq qalmalıdır.
- Çıxış qovluğundakı sınaq JSON faylının sintaksisini poz. Yenidən yüklə: JSON xətası çıxmalıdır. Orijinal faylı saxla.

## Sınaq nəticələri

Windows-da faktiki build və WinForms düymə sınağı uğurludur. Normal yükləmə 3 düzgün, 4 xətalı element göstərdi. Fayl olmayan, pozulmuş JSON, null, təkrar yükləmə və yaş sərhədləri sınaqdan keçdi. Avtomatlaşdırılmış sınaqda modal pəncərələr söndürülüb; real tətbiqdə fayl xətası MessageBox göstərir.

### Uğurlu yükləmə
![3 düzgün, 4 xətalı element](screenshots/success.png)

### Fayl tapılmadı
![Fayl olmadıqda xəta statusu](screenshots/missing.png)
