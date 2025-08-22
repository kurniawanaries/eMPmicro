PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS "Laporan" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Laporan" PRIMARY KEY AUTOINCREMENT,
    "Judul" TEXT NOT NULL,
    "Deskripsi" TEXT NOT NULL,
    "Status" INTEGER NOT NULL,
    "DibuatOleh" TEXT NOT NULL,
    "TanggalDibuat" TEXT NOT NULL
);
INSERT INTO Laporan VALUES(1,'Penganiayaan #001','Laporan penganiayaan di area terminal bus yang mengakibatkan luka-luka. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'IPDA Siti Nurhaliza','2025-07-21 12:07:45.563398');
INSERT INTO Laporan VALUES(2,'Cyber Crime #002','Penipuan melalui aplikasi investasi bodong. Laporan ini dibuat berdasarkan pengaduan masyarakat.',4,'AIPTU Ahmad Hidayat','2025-08-11 12:07:45.563553');
INSERT INTO Laporan VALUES(3,'Penganiayaan #003','Laporan penganiayaan di area terminal bus yang mengakibatkan luka-luka. Laporan ini dibuat berdasarkan pengaduan masyarakat.',0,'AIPTU Ahmad Hidayat','2025-06-27 12:07:45.563554');
INSERT INTO Laporan VALUES(4,'Pencurian Kendaraan Bermotor #004','Laporan pencurian motor Honda Vario 160cc warna hitam di area Mall Central Park. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'BRIGPOL Joko Widodo','2025-08-09 12:07:45.563555');
INSERT INTO Laporan VALUES(5,'Korupsi #005','Laporan dugaan korupsi dalam pengadaan barang di instansi pemerintah. Laporan ini dibuat berdasarkan pengaduan masyarakat.',4,'IPDA Siti Nurhaliza','2025-08-02 12:07:45.563556');
INSERT INTO Laporan VALUES(6,'Narkoba #006','Penemuan paket mencurigakan yang diduga berisi narkoba. Laporan ini dibuat berdasarkan pengaduan masyarakat.',2,'BRIGPOL Joko Widodo','2025-07-23 12:07:45.563559');
INSERT INTO Laporan VALUES(7,'Pencurian Kendaraan Bermotor #007','Laporan pencurian motor Honda Vario 160cc warna hitam di area Mall Central Park. Laporan ini dibuat berdasarkan pengaduan masyarakat.',2,'AIPTU Ahmad Hidayat','2025-07-28 12:07:45.56356');
INSERT INTO Laporan VALUES(8,'Pencucian Uang #008','Transaksi mencurigakan yang diduga pencucian uang haram. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'IPDA Siti Nurhaliza','2025-07-01 12:07:45.563561');
INSERT INTO Laporan VALUES(9,'Pencurian dengan Pemberatan #009','Pencurian dengan ancaman senjata tajam di minimarket. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'AIPTU Ahmad Hidayat','2025-08-02 12:07:45.563564');
INSERT INTO Laporan VALUES(10,'Penganiayaan #010','Laporan penganiayaan di area terminal bus yang mengakibatkan luka-luka. Laporan ini dibuat berdasarkan pengaduan masyarakat.',4,'AIPTU Ahmad Hidayat','2025-08-06 12:07:45.563566');
INSERT INTO Laporan VALUES(11,'Cyber Crime #011','Penipuan melalui aplikasi investasi bodong. Laporan ini dibuat berdasarkan pengaduan masyarakat.',2,'BRIGPOL Joko Widodo','2025-06-03 12:07:45.563567');
INSERT INTO Laporan VALUES(12,'Penipuan Online #012','Korban tertipu penjual online yang tidak mengirimkan barang setelah pembayaran. Laporan ini dibuat berdasarkan pengaduan masyarakat.',2,'AIPTU Ahmad Hidayat','2025-06-24 12:07:45.563567');
INSERT INTO Laporan VALUES(13,'Kecelakaan Lalu Lintas #013','Kecelakaan antara mobil dan motor di persimpangan Jalan Sudirman. Laporan ini dibuat berdasarkan pengaduan masyarakat.',1,'BRIPKA Maria Garcia','2025-07-26 12:07:45.563568');
INSERT INTO Laporan VALUES(14,'Penipuan Online #014','Korban tertipu penjual online yang tidak mengirimkan barang setelah pembayaran. Laporan ini dibuat berdasarkan pengaduan masyarakat.',4,'IPDA Siti Nurhaliza','2025-07-08 12:07:45.56357');
INSERT INTO Laporan VALUES(15,'Terorisme #015','Laporan penemuan barang mencurigakan di area publik. Laporan ini dibuat berdasarkan pengaduan masyarakat.',1,'AKP Budi Santoso','2025-06-28 12:07:45.563585');
INSERT INTO Laporan VALUES(16,'Pencucian Uang #016','Transaksi mencurigakan yang diduga pencucian uang haram. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'BRIPKA Maria Garcia','2025-07-19 12:07:45.563586');
INSERT INTO Laporan VALUES(17,'Kecelakaan Lalu Lintas #017','Kecelakaan antara mobil dan motor di persimpangan Jalan Sudirman. Laporan ini dibuat berdasarkan pengaduan masyarakat.',3,'AKP Budi Santoso','2025-06-26 12:07:45.563587');
INSERT INTO Laporan VALUES(18,'Pencurian dengan Pemberatan #018','Pencurian dengan ancaman senjata tajam di minimarket. Laporan ini dibuat berdasarkan pengaduan masyarakat.',1,'BRIPKA Maria Garcia','2025-07-26 12:07:45.563588');
INSERT INTO Laporan VALUES(19,'Kecelakaan Lalu Lintas #019','Kecelakaan antara mobil dan motor di persimpangan Jalan Sudirman. Laporan ini dibuat berdasarkan pengaduan masyarakat.',1,'AKP Budi Santoso','2025-06-22 12:07:45.563589');
INSERT INTO Laporan VALUES(20,'Penganiayaan #020','Laporan penganiayaan di area terminal bus yang mengakibatkan luka-luka. Laporan ini dibuat berdasarkan pengaduan masyarakat.',2,'IPDA Siti Nurhaliza','2025-08-17 12:07:45.56359');
INSERT INTO Laporan VALUES(21,'Hemm....','Hemm....',1,'Emil','2025-08-21 15:14:16.933336');
CREATE TABLE IF NOT EXISTS "Kasus" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Kasus" PRIMARY KEY AUTOINCREMENT,
    "NomorKasus" TEXT NOT NULL,
    "Status" INTEGER NOT NULL,
    "Penyidik" TEXT NOT NULL,
    "TanggalDibuat" TEXT NOT NULL,
    "TanggalSelesai" TEXT NULL,
    "CatatanPenyidik" TEXT NULL,
    "LaporanId" INTEGER NOT NULL,
    CONSTRAINT "FK_Kasus_Laporan_LaporanId" FOREIGN KEY ("LaporanId") REFERENCES "Laporan" ("Id") ON DELETE CASCADE
);
INSERT INTO Kasus VALUES(1,'KAS-2025-0001',2,'KOMBES Jusuf Kalla','2025-07-22 12:07:45.563398','2025-07-28 12:07:46.057561',NULL,1);
INSERT INTO Kasus VALUES(2,'KAS-2025-0002',5,'AKBP Megawati','2025-08-13 12:07:45.563553','2025-08-20 12:07:46.058075','Kasus telah ditutup dan diarsipkan',2);
INSERT INTO Kasus VALUES(3,'KAS-2025-0003',0,'KOMBES Bambang Trihatmodjo','2025-06-28 12:07:45.563554',NULL,NULL,3);
INSERT INTO Kasus VALUES(4,'KAS-2025-0004',2,'KOMBES Jusuf Kalla','2025-08-12 12:07:45.563555','2025-08-21 15:30:00.55186','Penyelidikan telah selesai, menunggu persetujuan supervisor',4);
INSERT INTO Kasus VALUES(5,'KAS-2025-0005',3,'KOMBES Susilo Bambang','2025-08-05 12:07:45.563556','2025-07-31 12:07:46.058082',NULL,5);
INSERT INTO Kasus VALUES(6,'KAS-2025-0006',1,'AKBP Sri Mulyani','2025-07-26 12:07:45.563559',NULL,'Kasus sedang dalam tahap penyelidikan mendalam',6);
INSERT INTO Kasus VALUES(7,'KAS-2025-0007',1,'KOMBES Bambang Trihatmodjo','2025-07-29 12:07:45.56356',NULL,'Kasus sedang dalam tahap penyelidikan mendalam',7);
INSERT INTO Kasus VALUES(8,'KAS-2025-0008',2,'KOMBES Jusuf Kalla','2025-07-02 12:07:45.563561','2025-07-24 12:07:46.058093',NULL,8);
INSERT INTO Kasus VALUES(9,'KAS-2025-0009',2,'AKBP Megawati','2025-08-05 12:07:45.563564','2025-07-25 12:07:46.058097',NULL,9);
INSERT INTO Kasus VALUES(10,'KAS-2025-0010',3,'KOMBES Jusuf Kalla','2025-08-09 12:07:45.563566','2025-08-10 12:07:46.0581',NULL,10);
INSERT INTO Kasus VALUES(11,'KAS-2025-0011',1,'KOMBES Susilo Bambang','2025-06-06 12:07:45.563567',NULL,'Kasus sedang dalam tahap penyelidikan mendalam',11);
INSERT INTO Kasus VALUES(12,'KAS-2025-0012',1,'KOMBES Bambang Trihatmodjo','2025-06-26 12:07:45.563567',NULL,'Kasus sedang dalam tahap penyelidikan mendalam',12);
INSERT INTO Kasus VALUES(13,'KAS-2025-0013',0,'KOMBES Bambang Trihatmodjo','2025-07-27 12:07:45.563568',NULL,NULL,13);
INSERT INTO Kasus VALUES(14,'KAS-2025-0014',3,'KOMBES Jusuf Kalla','2025-07-11 12:07:45.56357','2025-08-11 12:07:46.058107',NULL,14);
INSERT INTO Kasus VALUES(16,'KAS-2025-0016',2,'KOMBES Jusuf Kalla','2025-07-21 12:07:45.563586','2025-07-24 12:07:46.058199',NULL,16);
INSERT INTO Kasus VALUES(17,'KAS-2025-0017',2,'KOMBES Jusuf Kalla','2025-06-29 12:07:45.563587','2025-08-12 12:07:46.058206',NULL,17);
INSERT INTO Kasus VALUES(18,'KAS-2025-0018',0,'KOMBES Bambang Trihatmodjo','2025-07-27 12:07:45.563588',NULL,NULL,18);
INSERT INTO Kasus VALUES(19,'KAS-2025-0019',0,'KOMBES Jusuf Kalla','2025-06-25 12:07:45.563589',NULL,NULL,19);
INSERT INTO Kasus VALUES(20,'KAS-2025-0020',1,'KOMBES Bambang Trihatmodjo','2025-08-19 12:07:45.56359',NULL,'Kasus telah ditugaskan dan sedang dalam penyelidikan',20);
INSERT INTO Kasus VALUES(21,'KAS-2025-0021',0,'Menunggu Penugasan','2025-08-21 15:14:30.491053',NULL,NULL,21);
INSERT INTO Kasus VALUES(22,'KAS-2025-0015',0,'Menunggu Penugasan','2025-08-21 15:48:29.783677',NULL,NULL,15);
CREATE TABLE IF NOT EXISTS "Dokumen" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Dokumen" PRIMARY KEY AUTOINCREMENT,
    "NamaFile" TEXT NOT NULL,
    "JenisFile" TEXT NOT NULL,
    "UkuranFile" INTEGER NOT NULL,
    "TanggalUpload" TEXT NOT NULL,
    "DiunggahOleh" TEXT NOT NULL,
    "Deskripsi" TEXT NULL,
    "KasusId" INTEGER NOT NULL,
    CONSTRAINT "FK_Dokumen_Kasus_KasusId" FOREIGN KEY ("KasusId") REFERENCES "Kasus" ("Id") ON DELETE CASCADE
);
INSERT INTO Dokumen VALUES(1,'Rekaman_CCTV_001.bukti digital','Bukti Digital',6084608,'2025-08-19 12:07:45.563559','AKBP Sri Mulyani','Dokumen Bukti Digital untuk kasus KAS-2025-0006',6);
INSERT INTO Dokumen VALUES(2,'Bukti_Fisik_002.laporan tambahan','Laporan Tambahan',6470656,'2025-08-12 12:07:45.563568','KOMBES Bambang Trihatmodjo','Dokumen Laporan Tambahan untuk kasus KAS-2025-0013',13);
INSERT INTO Dokumen VALUES(3,'Rekaman_CCTV_003.dokumen','Dokumen',2468864,'2025-07-19 12:07:45.563587','KOMBES Jusuf Kalla','Dokumen Dokumen untuk kasus KAS-2025-0017',17);
INSERT INTO Dokumen VALUES(4,'Foto_Saksi_004.video','Video',2368512,'2025-07-03 12:07:45.563554','KOMBES Bambang Trihatmodjo','Dokumen Video untuk kasus KAS-2025-0003',3);
INSERT INTO Dokumen VALUES(5,'Surat_Pernyataan_005.foto','Foto',1133568,'2025-07-29 12:07:45.563559','AKBP Sri Mulyani','Dokumen Foto untuk kasus KAS-2025-0006',6);
INSERT INTO Dokumen VALUES(6,'Foto_Saksi_006.pdf','PDF',1270784,'2025-07-04 12:07:45.563589','KOMBES Jusuf Kalla','Dokumen PDF untuk kasus KAS-2025-0019',19);
INSERT INTO Dokumen VALUES(7,'Surat_Pernyataan_007.foto','Foto',6643712,'2025-08-27 12:07:45.563555','KOMBES Jusuf Kalla','Dokumen Foto untuk kasus KAS-2025-0004',4);
INSERT INTO Dokumen VALUES(8,'Foto_TKP_008.video','Video',5425152,'2025-07-11 12:07:45.563561','KOMBES Jusuf Kalla','Dokumen Video untuk kasus KAS-2025-0008',8);
INSERT INTO Dokumen VALUES(9,'Foto_TKP_009.laporan tambahan','Laporan Tambahan',4770816,'2025-06-27 12:07:45.563567','KOMBES Bambang Trihatmodjo','Dokumen Laporan Tambahan untuk kasus KAS-2025-0012',12);
INSERT INTO Dokumen VALUES(10,'Foto_TKP_010.video','Video',1268736,'2025-08-29 12:07:45.56359','KOMBES Jusuf Kalla','Dokumen Video untuk kasus KAS-2025-0020',20);
INSERT INTO Dokumen VALUES(11,'Rekaman_CCTV_011.pdf','PDF',2572288,'2025-08-28 12:07:45.56359','KOMBES Jusuf Kalla','Dokumen PDF untuk kasus KAS-2025-0020',20);
INSERT INTO Dokumen VALUES(12,'Bukti_Fisik_012.dokumen','Dokumen',2128896,'2025-08-18 12:07:45.563566','KOMBES Jusuf Kalla','Dokumen Dokumen untuk kasus KAS-2025-0010',10);
INSERT INTO Dokumen VALUES(13,'Dokumen_Pendukung_013.laporan tambahan','Laporan Tambahan',1771520,'2025-07-26 12:07:45.563561','KOMBES Jusuf Kalla','Dokumen Laporan Tambahan untuk kasus KAS-2025-0008',8);
INSERT INTO Dokumen VALUES(14,'Rekaman_CCTV_014.video','Video',4188160,'2025-08-18 12:07:45.563586','KOMBES Jusuf Kalla','Dokumen Video untuk kasus KAS-2025-0016',16);
INSERT INTO Dokumen VALUES(15,'Foto_Saksi_015.foto','Foto',1718272,'2025-08-27 12:07:45.563566','KOMBES Jusuf Kalla','Dokumen Foto untuk kasus KAS-2025-0010',10);
INSERT INTO Dokumen VALUES(16,'asdf','PDF',0,'2025-08-21 15:33:08.476657','AKBP Sri Mulyani','asdfadsf',6);
INSERT INTO Dokumen VALUES(17,'asdf','Laporan Tambahan',0,'2025-08-21 15:49:38.327044','KOMBES Jusuf Kalla','sadf',1);
DELETE FROM sqlite_sequence;
INSERT INTO sqlite_sequence VALUES('Laporan',21);
INSERT INTO sqlite_sequence VALUES('Kasus',22);
INSERT INTO sqlite_sequence VALUES('Dokumen',17);
CREATE INDEX "IX_Dokumen_KasusId" ON "Dokumen" ("KasusId");
CREATE UNIQUE INDEX "IX_Kasus_LaporanId" ON "Kasus" ("LaporanId");
CREATE UNIQUE INDEX "IX_Kasus_NomorKasus" ON "Kasus" ("NomorKasus");
CREATE INDEX "IX_Kasus_Status" ON "Kasus" ("Status");
CREATE INDEX "IX_Laporan_Status" ON "Laporan" ("Status");
COMMIT;
