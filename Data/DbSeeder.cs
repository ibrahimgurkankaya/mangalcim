using MangalcimWeb.Models;

namespace MangalcimWeb.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Name = "Karışık Izgara", Description = "Dana, kuzu ve tavuk karışımı özel ızgara tabağı", Price = 380, Category = "Izgara", IsActive = true },
                new Product { Name = "Adana Kebap", Description = "Özel baharatlarla hazırlanmış el yapımı Adana kebap", Price = 280, Category = "Kebap", IsActive = true },
                new Product { Name = "Urfa Kebap", Description = "Az acılı, yumuşacık Urfa usulü kebap", Price = 270, Category = "Kebap", IsActive = true },
                new Product { Name = "Piliç Şiş", Description = "Marine edilmiş tavuk göğsü şiş", Price = 220, Category = "Izgara", IsActive = true },
                new Product { Name = "Dana Antrikot", Description = "250gr özel kesim dana antrikot ızgara", Price = 450, Category = "Et", IsActive = true },
                new Product { Name = "Kuzu Pirzola", Description = "Taze kuzu pirzola, yanında közlenmiş sebze", Price = 420, Category = "Et", IsActive = true },
                new Product { Name = "Köfte", Description = "El yapımı ızgara köfte porsiyon", Price = 200, Category = "Köfte", IsActive = true },
                new Product { Name = "Lahmacun", Description = "Kıymalı ince hamur lahmacun (4 adet)", Price = 120, Category = "Pide & Lahmacun", IsActive = true }
            );
        }

        if (!db.GalleryImages.Any())
        {
            db.GalleryImages.AddRange(
                new GalleryImage { Title = "Ateşli Izgara", ImageUrl = "/images/gallery1.jpg" },
                new GalleryImage { Title = "Mangal Keyfi", ImageUrl = "/images/gallery2.jpg" },
                new GalleryImage { Title = "Özel Kebap", ImageUrl = "/images/gallery3.jpg" },
                new GalleryImage { Title = "Et Dünyası", ImageUrl = "/images/gallery4.jpg" }
            );
        }

        db.SaveChanges();
    }
}
