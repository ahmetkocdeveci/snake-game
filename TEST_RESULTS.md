# Test doğrulama sonuçları

Referans: `Snake_Game_Test_Cases.docx` (07.10.2026).
Doğrulama: 24.12.2026, Windows ve .NET Framework 4.8.

| Test | Beklenen davranış | Sonuç |
| --- | --- | --- |
| TC-001 | Alan merkezinde beyaz 10×10 baş; forma eklenmiş | PASS |
| TC-002 | Dört duvarda hareket durur, mesaj tam olarak `You Lost` | PASS |
| TC-003 | Yem yenince tam bir segment eklenir; yeni yem alan içinde olur | PASS |
| TC-004 | Kırmızı 10×10 yem; alan içinde ve forma eklenmiş | PASS |
| TC-005 | A/D/W/S doğru ±10 hareketi verir ve timer başlar | PASS |
| TC-006 | Gövde çarpışmasında timer durur; mesaj `You Lost` | PASS |
| TC-007 | Yeni oluşturulan segment forma eklenir | PASS |
| TC-008 | Başlangıçta yalnız baş vardır; `lenght_of_Snake = 0` | PASS |
| TC-009 | En son kuyruk segmenti de çarpışma kontrolüne dahil edilir | PASS |

`scripts/test.ps1` gerçek Form1 sınıfını ve Windows Forms kontrollerini derleyip
test eder. Yalnızca modal mesaj kutusunu gösteren metot test sınıfında değiştirilir;
mesajın tam metni, bir kez çağrılması ve gösterilmeden önce timer'ın durması doğrulanır.
Pencerenin ekrandaki görünümü otomatik test kapsamına dahil değildir.

Ek kontroller: büyük harfli WASD, ilgisiz tuşla oyunun başlamaması, kayıp sonrası
timer'ın yeniden başlamaması, tekrarlanan kayıp mesajlarının engellenmesi ve
yem yeme anında yanlış gövde çarpışması oluşmaması.

`BASLAT.cmd` ayrıca çalıştırıldı; kaynak derlemesi tamamlandı ve `Snake Game`
başlıklı uygulama süreci açıldı. Orijinal DOCX raporu geçmişteki 5 PASS / 4 FAIL
bulgularını korur; bu dosya düzeltmelerden sonraki doğrulamayı kaydeder.
