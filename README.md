Kurumsal Filo ve Araç Kiralama Yönetim Platformu (Enterprise Fleet & Rent-A-Car System)
Bu proje, modern bir araç kiralama şirketinin operasyonel, idari ve finansal süreçlerini sıfır hata prensibiyle yönetebilmesi için Nesne Yönelimli Programlama (OOP) standartları gözetilerek C#/.NET altyapısında geliştirilmiş uçtan uca bir otomasyon sistemidir. Sistem, standart veri giriş-çıkış (CRUD) işlemlerinin ötesine geçerek, işletmenin tüm yaşam döngüsünü dijitalleştiren modüler bir mimari sunar:  
CS
+ 1
Gelişmiş Envanter ve Yaşam Döngüsü Takibi: Araçların anlık statüleri (Müsait, Kirada, Rezerve, Bakımda) ile birlikte sigorta, muayene ve periyodik bakım periyotlarının entegre bir yapıda izlenmesi.  
CS
+ 1
Finans, Operasyon ve Ceza Yönetimi: Dinamik kiralama bedelleri, depozito kesintileri, trafik cezalarının tahsilat durumları ve çoklu ödeme tiplerinin tek merkezden yönetimi.  
CS
+ 2
Rol Tabanlı Erişim Kontrolü (RBAC) ve Güvenlik: Yönetici, Muhasebe, Operatör ve Kiralama Personeli gibi departmanların yalnızca kendi yetki sınırları dahilinde işlem yapmasını sağlayan izolasyon katmanı.  
CS
Veritabanı Mimarisi ve Veri Bütünlüğü (Database Architecture)
Projenin temelini oluşturan arac_kiralama_db veritabanı, veri tutarlılığını (Data Integrity) maksimize edecek şekilde tam ilişkisel (RDBMS) bir modelle kurgulanmıştır:  
SQL
İlişkisel Kısıtlamalar ve Kaskad (Cascade) Mimari: Tablolar arası güçlü FOREIGN KEY yapıları oluşturulmuş ve silinme işlemlerinde yetim veri (orphan data) kalmaması için ON DELETE CASCADE kuralları uygulanmıştır. Bu sayede veri bütünlüğü doğrudan veritabanı motoru seviyesinde garanti altına alınmıştır.  
SQL
+ 1
Mükerrer Kayıt Önleme (Data Anomaly Prevention): Müşterilerin T.C. Kimlik Numarası (TcNo), araç Plaka bilgisi ve KiralamaNo gibi kritik tanımlayıcılara UNIQUE kısıtlaması atanarak sisteme aynı verinin iki kez işlenmesi bloklanmıştır.  
SQL
Kriptografik Güvenlik: Sistem yöneticisi dahil tüm kullanıcı şifreleri, açık metin (plain-text) yerine modern güvenlik standartlarına uygun olarak SHA256 algoritması ile hash'lenerek şifrelenmiştir.  
SQL
Lokalizasyon Uyumu: Veritabanı derlemesinde utf8mb4 karakter seti ve utf8mb4_unicode_ci standartları tercih edilerek Türkçe karakter sorunları mimari düzeyde engellenmiştir.  
SQL
