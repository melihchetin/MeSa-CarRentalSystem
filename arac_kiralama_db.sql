-- Veritabanı Oluşturma
CREATE DATABASE IF NOT EXISTS `arac_kiralama_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `arac_kiralama_db`;

-- 1. Kullanıcılar Tablosu
CREATE TABLE IF NOT EXISTS Kullanicilar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AdSoyad VARCHAR(100) NOT NULL,
    KullaniciAdi VARCHAR(50) NOT NULL UNIQUE,
    Sifre VARCHAR(255) NOT NULL,
    Rol VARCHAR(30) NOT NULL,
    SonGiris DATETIME NULL
);

-- 2. Müşteriler Tablosu
CREATE TABLE IF NOT EXISTS Musteriler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TcNo VARCHAR(11) NOT NULL UNIQUE,
    AdSoyad VARCHAR(100) NOT NULL,
    Telefon VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    Adres TEXT,
    EhliyetNo VARCHAR(20) NOT NULL,
    EhliyetVerilisTarihi DATE NOT NULL
);

-- 3. Araç Markaları Tablosu
CREATE TABLE IF NOT EXISTS AracMarkalari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    MarkaAdi VARCHAR(100) NOT NULL UNIQUE
);

-- 4. Araç Modelleri Tablosu
CREATE TABLE IF NOT EXISTS AracModelleri (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    MarkaId INT NOT NULL,
    ModelAdi VARCHAR(100) NOT NULL,
    Segment VARCHAR(50) NOT NULL,
    YakitTipi VARCHAR(50) NOT NULL,
    VitesTipi VARCHAR(50) NOT NULL,
    FOREIGN KEY (MarkaId) REFERENCES AracMarkalari(Id) ON DELETE CASCADE
);

-- 5. Araçlar Tablosu
CREATE TABLE IF NOT EXISTS Araclar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Plaka VARCHAR(20) NOT NULL UNIQUE,
    MarkaId INT NOT NULL,
    ModelId INT NOT NULL,
    ModelYili INT NOT NULL,
    Renk VARCHAR(50) NOT NULL,
    GunlukFiyat DECIMAL(10,2) NOT NULL,
    Durum VARCHAR(30) NOT NULL,
    Km INT NOT NULL,
    SasiNo VARCHAR(50) NOT NULL,
    SigortaBitis DATE NOT NULL,
    MuayeneBitis DATE NOT NULL,
    Aciklama TEXT,
    FOREIGN KEY (MarkaId) REFERENCES AracMarkalari(Id),
    FOREIGN KEY (ModelId) REFERENCES AracModelleri(Id)
);

-- 6. Kiralamalar Tablosu
CREATE TABLE IF NOT EXISTS Kiralamalar (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KiralamaNo VARCHAR(20) NOT NULL UNIQUE,
    MusteriId INT NOT NULL,
    AracId INT NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    BitisTarihi DATETIME NOT NULL,
    GunSayisi INT NOT NULL,
    ToplamTutar DECIMAL(10,2) NOT NULL,
    Depozito DECIMAL(10,2) NOT NULL,
    Durum VARCHAR(30) NOT NULL,
    FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id),
    FOREIGN KEY (AracId) REFERENCES Araclar(Id)
);

-- 7. Ödemeler Tablosu
CREATE TABLE IF NOT EXISTS Odemeler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KiralamaId INT NOT NULL,
    OdemeTarihi DATETIME NOT NULL,
    OdemeTipi VARCHAR(30) NOT NULL,
    Tutar DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (KiralamaId) REFERENCES Kiralamalar(Id) ON DELETE CASCADE
);

-- 8. Bakım Kayıtları Tablosu
CREATE TABLE IF NOT EXISTS BakimKayitlari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AracId INT NOT NULL,
    BakimTipi VARCHAR(100) NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    BitisTarihi DATETIME,
    Maliyet DECIMAL(10,2),
    Aciklama TEXT,
    FOREIGN KEY (AracId) REFERENCES Araclar(Id) ON DELETE CASCADE
);

-- 9. Trafik Cezaları Tablosu
CREATE TABLE IF NOT EXISTS TrafikCezalari (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AracId INT NOT NULL,
    MusteriId INT NOT NULL,
    CezaTutari DECIMAL(10,2) NOT NULL,
    Tarih DATETIME NOT NULL,
    Aciklama TEXT,
    OdendiMi BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (AracId) REFERENCES Araclar(Id),
    FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
);

-- Varsayılan Yönetici Hesabını Ekleme
-- Kullanıcı Adı: admin
-- Şifre: admin123 (Aşağıdaki değer SHA256 ile şifrelenmiş halidir)
INSERT IGNORE INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, Rol) 
VALUES ('Sistem Yöneticisi', 'admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Yönetici');
