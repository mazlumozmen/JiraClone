# JiraClone

Basit bir proje ve görev yönetim uygulaması. Jira'dan ilham alınarak, ASP.NET Core MVC ile geliştirilmiştir. Kullanıcılar proje oluşturabilir, projelere görev (issue) ekleyebilir ve görevleri bir Kanban board üzerinden takip edebilir.

Bu proje, ASP.NET Core MVC, Entity Framework Core ve ASP.NET Core Identity ile full-stack web geliştirme pratiği yapmak amacıyla geliştirilmiştir.

## Özellikler

- 🔐 Kullanıcı kayıt/giriş sistemi (ASP.NET Core Identity)
- 📁 Proje oluşturma, listeleme, düzenleme, silme
- ✅ Görev (issue) oluşturma, düzenleme, silme
- 📌 Görev durumları: Todo / In Progress / Done
- 📋 Kanban board görünümü ile görevleri durumlarına göre görüntüleme ve güncelleme
- 🔒 Sadece giriş yapmış kullanıcılar proje/görev oluşturabilir

## Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core
- **Veritabanı:** SQLite
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap

## Proje Yapısı

```
JiraClone/
├── JiraClone.Web/
│   ├── Controllers/
│   │   ├── ProjectsController.cs
│   │   └── IssuesController.cs
│   ├── Models/
│   │   ├── Project.cs
│   │   ├── Issue.cs
│   │   └── IssueStatus.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Views/
│   │   ├── Projects/
│   │   └── Issues/
│   └── Migrations/
└── JiraClone.sln
```

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya üzeri)

### Adımlar

1. Repoyu klonla:
   ```bash
   git clone https://github.com/KULLANICI_ADIN/JiraClone.git
   cd JiraClone/JiraClone.Web
   ```

2. Gerekli paketleri yükle:
   ```bash
   dotnet restore
   ```

3. Veritabanını oluştur:
   ```bash
   dotnet ef database update
   ```

4. Uygulamayı çalıştır:
   ```bash
   dotnet run
   ```

5. Tarayıcıda aç:
   ```
   http://localhost:5211
   ```

## Kullanım

1. **Kayıt Ol** ile bir hesap oluştur
2. **Projects** sekmesinden yeni bir proje oluştur
3. **Issues** sekmesinden projene görevler ekle
4. **Board** sayfasından görevlerini Kanban board üzerinde takip et, durumlarını güncelle

## Ekran Görüntüleri



## Yol Haritası

- [x] Kullanıcı auth sistemi
- [x] Proje CRUD
- [x] Görev CRUD
- [x] Kanban board (temel versiyon)
- [ ] Drag & drop ile durum değiştirme
- [ ] Görev atama (assignee) seçimi için kullanıcı dropdown'ı
- [ ] Deploy (Azure / Railway)

## Lisans

Bu proje kişisel öğrenme ve portfolyo amacıyla geliştirilmiştir.
