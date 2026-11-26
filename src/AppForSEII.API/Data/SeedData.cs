using AppForSEII.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Data
{
    public class SeedData
    {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger)
        {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try
            {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try
            {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");
            }

            try
            {
                SeedGenerosEditorialesYLibros(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Books, Genres and Editorials in the Database.");
            }

            try
            {
                SeedMetodosPago(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Payment Methods in the Database.");
            }

            try
            {
                SeedOperaciones(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding Resenas, Compras, Subastas and Reposiciones in the Database.");
            }
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
        {
            foreach (string roleName in roles)
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    IdentityRole role = new IdentityRole
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpper()
                    };
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles)
        {
            // 1. Administradora
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");
                user.EmailConfirmed = true;
                user.PhoneNumber = "661519200";
                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[0]).Wait(); // Administrator
                }
            }

            // 2. Empleado
            if (userManager.FindByNameAsync("carlos@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("2", "Carlos", "González Ruiz", "carlos@uclm.es");
                user.EmailConfirmed = true;
                user.PhoneNumber = "691514300";
                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[1]).Wait(); // Employee
                }
            }

            // 3. Cliente 1
            if (userManager.FindByNameAsync("peter@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("3", "Peter", "Jackson", "peter@uclm.es");
                user.EmailConfirmed = true;
                user.PhoneNumber = "677579707";
                var result = userManager.CreateAsync(user, "OtherPass12$");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait(); // Customer
                }
            }

            // 4. Cliente 2
            if (userManager.FindByNameAsync("laura@uclm.es").Result == null)
            {
                ApplicationUser user = new ApplicationUser("4", "Laura", "Gómez Pérez", "laura@uclm.es");
                user.EmailConfirmed = true;
                user.PhoneNumber = "625662006";
                var result = userManager.CreateAsync(user, "OtherPass12$");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait(); // Customer
                }
            }
        }

        public static void SeedGenerosEditorialesYLibros(ApplicationDbContext dbcontext)
        {
            // 1. GÉNEROS (4 instancias)
            string[] nombresGeneros = { "Ciencia Ficción", "Fantasía Épica", "Novela Histórica", "Terror Psicológico" };
            List<Genero> generos = new List<Genero>();

            foreach (string nombre in nombresGeneros)
            {
                var genero = dbcontext.Genero.FirstOrDefault(g => g.Nombre == nombre);
                if (genero == null)
                {
                    genero = new Genero { Nombre = nombre };
                    dbcontext.Genero.Add(genero);
                }
                generos.Add(genero);
            }

            // 2. EDITORIALES (4 instancias)
            string[] nombresEditoriales = { "Minotauro", "Ediciones Nova", "Alianza Editorial", "Plaza & Janés" };
            List<Editorial> editoriales = new List<Editorial>();

            foreach (string nombre in nombresEditoriales)
            {
                var editorial = dbcontext.Editorial.FirstOrDefault(e => e.Nombre == nombre);
                if (editorial == null)
                {
                    editorial = new Editorial { Nombre = nombre };
                    dbcontext.Editorial.Add(editorial);
                }
                editoriales.Add(editorial);
            }

            dbcontext.SaveChanges();

            // 3. LIBROS (4 instancias con TipoLibro >= 10 caracteres por la validación StringLength)
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Dune") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "Dune",
                    TipoLibro = "Tapa Blanda", // 11 caracteres
                    Autor = "Frank Herbert",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(1965, 8, 1),
                    PrecioCompra = 19.99m,
                    Stock = 50,
                    PrecioPuja = 10.00m,
                    PrecioReposicion = 12.00m,
                    GeneroId = generos[0].Id,
                    EditorialId = editoriales[1].Id,
                    FechaSubasta = new DateTime(2026, 11, 15)
                });
            }

            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "El Señor de los Anillos") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "El Señor de los Anillos",
                    TipoLibro = "Edición Tapa Dura", // 17 caracteres
                    Autor = "J.R.R. Tolkien",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(1954, 7, 29),
                    PrecioCompra = 35.50m,
                    Stock = 25,
                    PrecioPuja = 18.00m,
                    PrecioReposicion = 22.00m,
                    GeneroId = generos[1].Id,
                    EditorialId = editoriales[0].Id,
                    FechaSubasta = new DateTime(2026, 11, 20)
                });
            }

            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Los Pilares de la Tierra") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "Los Pilares de la Tierra",
                    TipoLibro = "Edición de Bolsillo", // 19 caracteres
                    Autor = "Ken Follett",
                    CalificacionMedia = 4,
                    FechaLanzamiento = new DateTime(1989, 9, 1),
                    PrecioCompra = 24.90m,
                    Stock = 40,
                    PrecioPuja = 12.50m,
                    PrecioReposicion = 15.00m,
                    GeneroId = generos[2].Id,
                    EditorialId = editoriales[3].Id,
                    FechaSubasta = new DateTime(2026, 12, 1)
                });
            }

            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "El Resplandor") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "El Resplandor",
                    TipoLibro = "Tapa Blanda", // 11 caracteres
                    Autor = "Stephen King",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(1977, 1, 28),
                    PrecioCompra = 18.50m,
                    Stock = 30,
                    PrecioPuja = 9.00m,
                    PrecioReposicion = 11.00m,
                    GeneroId = generos[3].Id,
                    EditorialId = editoriales[2].Id,
                    FechaSubasta = new DateTime(2026, 12, 10)
                });
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Patrones de Diseño") == null) {
                var libroReposicion = new Libro {
                    Titulo = "Patrones de Diseño",
                    TipoLibro = "Tapa Dura",
                    Autor = "Erich Gamma",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(2026, 10, 26),
                    PrecioCompra = 45.00m,
                    PrecioReposicion = 35.50m,
                    Stock = 0, // CRÍTICO para que el Where(l => l.Stock == 0) lo encuentre
                    PrecioPuja = 20.00m,
                    GeneroId = generos[0].Id,    
                    EditorialId = editoriales[0].Id, 
                    FechaSubasta = new DateTime(2026, 12, 1)
                };
                dbcontext.Libro.Add(libroReposicion);
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Fundación") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "Fundación",
                    TipoLibro = "Edición Tapa Dura", // 17 caracteres
                    Autor = "Isaac Asimov",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(1951, 6, 1),
                    PrecioCompra = 22.50m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 11.00m,
                    PrecioReposicion = 16.00m,
                    GeneroId = generos[0].Id, // Ciencia Ficción
                    EditorialId = editoriales[1].Id, // Ediciones Nova
                    FechaSubasta = new DateTime(2026, 12, 5)
                });
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "El Nombre del Viento") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "El Nombre del Viento",
                    TipoLibro = "Tapa Blanda", // 11 caracteres
                    Autor = "Patrick Rothfuss",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(2007, 3, 27),
                    PrecioCompra = 25.00m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 12.00m,
                    PrecioReposicion = 18.50m,
                    GeneroId = generos[1].Id, // Fantasía Épica
                    EditorialId = editoriales[3].Id, // Plaza & Janés
                    FechaSubasta = new DateTime(2026, 12, 10)
                });
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "El Médico") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "El Médico",
                    TipoLibro = "Edición de Bolsillo", // 19 caracteres
                    Autor = "Noah Gordon",
                    CalificacionMedia = 4,
                    FechaLanzamiento = new DateTime(1986, 8, 7),
                    PrecioCompra = 21.00m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 10.00m,
                    PrecioReposicion = 14.50m,
                    GeneroId = generos[2].Id, // Novela Histórica
                    EditorialId = editoriales[2].Id, // Alianza Editorial
                    FechaSubasta = new DateTime(2026, 12, 12)
                });
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "It (Eso)") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "It (Eso)",
                    TipoLibro = "Edición Tapa Dura", // 17 caracteres
                    Autor = "Stephen King",
                    CalificacionMedia = 5,
                    FechaLanzamiento = new DateTime(1986, 9, 15),
                    PrecioCompra = 28.90m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 15.00m,
                    PrecioReposicion = 21.00m,
                    GeneroId = generos[3].Id, // Terror Psicológico
                    EditorialId = editoriales[3].Id, // Plaza & Janés
                    FechaSubasta = new DateTime(2026, 12, 15)
                });
            }
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Fahrenheit 451") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "Fahrenheit 451",
                    TipoLibro = "Edición Especial", // 16 caracteres
                    Autor = "Ray Bradbury",
                    CalificacionMedia = 4,
                    FechaLanzamiento = new DateTime(1953, 10, 19),
                    PrecioCompra = 18.00m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 9.00m,
                    PrecioReposicion = 12.50m,
                    GeneroId = generos[0].Id, // Ciencia Ficción
                    EditorialId = editoriales[0].Id, // Minotauro
                    FechaSubasta = new DateTime(2026, 12, 20)
                });
            } 
            if (dbcontext.Libro.FirstOrDefault(l => l.Titulo == "Roma Soy Yo") == null)
            {
                dbcontext.Libro.Add(new Libro
                {
                    Titulo = "Roma Soy Yo",
                    TipoLibro = "Edición Tapa Dura", // 17 caracteres
                    Autor = "Santiago Posteguillo",
                    CalificacionMedia = 4,
                    FechaLanzamiento = new DateTime(2022, 4, 5),
                    PrecioCompra = 23.90m,
                    Stock = 0, // CRÍTICO: Stock a 0
                    PrecioPuja = 12.00m,
                    PrecioReposicion = 17.00m,
                    GeneroId = generos[2].Id, // Novela Histórica
                    EditorialId = editoriales[1].Id, // Ediciones Nova
                    FechaSubasta = new DateTime(2026, 12, 22)
                });
            }

            dbcontext.SaveChanges();
        }

        public static void SeedMetodosPago(ApplicationDbContext dbcontext)
        {
            // 1. VISA (3 instancias)
            if (!dbcontext.Visa.Any())
            {
                dbcontext.Visa.AddRange(
                    new Visa("4532015112830366", "12/28"),
                    new Visa("4916820904815521", "08/27"),
                    new Visa("4024007184930129", "05/29")
                );
            }

            // 2. PAYPAL (3 instancias)
            if (!dbcontext.Paypal.Any())
            {
                dbcontext.Paypal.AddRange(
                    new Paypal("600111222"),
                    new Paypal("600333444"),
                    new Paypal("600555666")
                );
            }

            // 3. GOOGLE PAY (3 instancias)
            if (!dbcontext.GooglePay.Any())
            {
                dbcontext.GooglePay.AddRange(
                    new GooglePay("peter@uclm.es"),
                    new GooglePay("laura@uclm.es"),
                    new GooglePay("elena@uclm.es")
                );
            }

            dbcontext.SaveChanges();
        }

        public static void SeedOperaciones(ApplicationDbContext dbcontext)
        {
            var admin = dbcontext.ApplicationUsers.FirstOrDefault(u => u.UserName == "elena@uclm.es");
            var peter = dbcontext.ApplicationUsers.FirstOrDefault(u => u.UserName == "peter@uclm.es");
            var laura = dbcontext.ApplicationUsers.FirstOrDefault(u => u.UserName == "laura@uclm.es");

            var libros = dbcontext.Libro.ToList();
            var visa = dbcontext.Visa.FirstOrDefault();
            var paypal = dbcontext.Paypal.FirstOrDefault();
            var gpay = dbcontext.GooglePay.FirstOrDefault();

            
            if (admin == null || peter == null || laura == null || libros.Count < 4 || visa == null || paypal == null || gpay == null)
            {
                return;
            }

            // =========================================================================
            // 1. RESEÑAS Y RESENAITEMS (3 Reseñas y 4 ResenaItems)
            // =========================================================================
            if (!dbcontext.Resena.Any())
            {
                var resena1 = new Resena(
                    DateTime.Now.AddDays(-10),
                    "Ficción maestra",
                    new List<ResenaItem>(),
                    peter,
                    "Peter",
                    "Jackson",
                    "peter@uclm.es",
                    "611223344"
                );
                resena1.ResenaItems.Add(new ResenaItem(5, "Dune es un libro imprescindible, ambientación increíble.", libros[0].Id, libros[0], resena1, 0));
                resena1.ResenaItems.Add(new ResenaItem(5, "Tolkien creó un universo inigualable en esta edición.", libros[1].Id, libros[1], resena1, 0));

                var resena2 = new Resena(
                    DateTime.Now.AddDays(-5),
                    "Gran historia",
                    new List<ResenaItem>(),
                    laura,
                    "Laura",
                    "Gómez Pérez",
                    "laura@uclm.es",
                    "655443322"
                );
                resena2.ResenaItems.Add(new ResenaItem(4, "Ken Follett te atrapa desde el primer capítulo.", libros[2].Id, libros[2], resena2, 0));

                var resena3 = new Resena(
                    DateTime.Now.AddDays(-2),
                    "Terror del bueno",
                    new List<ResenaItem>(),
                    peter,
                    "Peter",
                    "Jackson",
                    "peter@uclm.es",
                    "611223344"
                );
                resena3.ResenaItems.Add(new ResenaItem(5, "Una atmósfera agobiante y magistral por parte de King.", libros[3].Id, libros[3], resena3, 0));

                dbcontext.Resena.AddRange(resena1, resena2, resena3);
                dbcontext.SaveChanges();
            }

            // =========================================================================
            // 2. COMPRAS Y COMPRAITEMS (3 Compras y 4 CompraItems)
            // =========================================================================
            if (!dbcontext.Compra.Any())
            {
                var compra1 = new Compra(DateTime.Now.AddDays(-15), new List<CompraItem>(), "DESC10", peter, visa, "Calle Mayor 10, Albacete");
                compra1.CompraItems.Add(new CompraItem(2, libros[0], compra1));
                compra1.CompraItems.Add(new CompraItem(1, libros[1], compra1));
                compra1.PrecioTotal = decimal.Round(compra1.CompraItems.Sum(ci => ci.Libro.PrecioCompra * ci.Cantidad), 2);

                var compra2 = new Compra(DateTime.Now.AddDays(-7), new List<CompraItem>(), "SIN_CODIGO", laura, paypal, "Avenida de España 25, Albacete");
                compra2.CompraItems.Add(new CompraItem(1, libros[2], compra2));
                compra2.PrecioTotal = decimal.Round(compra2.CompraItems.Sum(ci => ci.Libro.PrecioCompra * ci.Cantidad), 2);

                var compra3 = new Compra(DateTime.Now.AddDays(-1), new List<CompraItem>(), "PROMO2026", peter, gpay, "Calle Mayor 10, Albacete");
                compra3.CompraItems.Add(new CompraItem(3, libros[3], compra3));
                compra3.PrecioTotal = decimal.Round(compra3.CompraItems.Sum(ci => ci.Libro.PrecioCompra * ci.Cantidad), 2);

                dbcontext.Compra.AddRange(compra1, compra2, compra3);
                dbcontext.SaveChanges();
            }

            // =========================================================================
            // 3. SUBASTAS Y SUBASTAITEMS (3 Subastas y 4 SubastaItems)
            // (Usamos Id = 0 para que SQL Server autogenere el valor IDENTITY sin fallar)
            // =========================================================================
            if (!dbcontext.Subasta.Any())
            {
                var subasta1 = new Subasta(0, DateTime.Now.AddDays(10), 45.00m, new List<SubastaItem>(), visa, peter, "Puja por lote de ciencia ficción y fantasía");
                subasta1.SubastaItems.Add(new SubastaItem(subasta1, "Primera edición bien conservada", 20.00m, libros[0]));
                subasta1.SubastaItems.Add(new SubastaItem(subasta1, "Edición coleccionista ilustrada", 25.00m, libros[1]));

                var subasta2 = new Subasta(0, DateTime.Now.AddDays(15), 18.00m, new List<SubastaItem>(), paypal, laura, "Puja por ejemplar histórico");
                subasta2.SubastaItems.Add(new SubastaItem(subasta2, "Ejemplar firmado por el autor", 18.00m, libros[2]));

                var subasta3 = new Subasta(0, DateTime.Now.AddDays(20), 15.00m, new List<SubastaItem>(), gpay, peter, "Puja por novela de Stephen King");
                subasta3.SubastaItems.Add(new SubastaItem(subasta3, "Edición especial aniversario", 15.00m, libros[3]));

                dbcontext.Subasta.AddRange(subasta1, subasta2, subasta3);
                dbcontext.SaveChanges();
            }

            // =========================================================================
            // 4. REPOSICIONES Y REPOSICIONITEMS (3 Reposiciones y 4 ReposicionItems)
            // =========================================================================
            if (!dbcontext.Reposicion.Any())
            {
                var repo1 = new Reposicion(
                    0,
                    "Reposición trimestral Sci-Fi",
                    "Elena",
                    "Navarro",
                    "Martínez",
                    "967599200",
                    visa,
                    DateTime.Now.AddDays(-20),
                    340.00m,
                    "Pedido urgente a distribuidora central",
                    admin,
                    new List<ReposicionItem>()
                );
                repo1.ReposicionItems.Add(new ReposicionItem(repo1, 10, libros[0])); // 10 * 12.00 = 120
                repo1.ReposicionItems.Add(new ReposicionItem(repo1, 10, libros[1])); // 10 * 22.00 = 220

                var repo2 = new Reposicion(
                    0,
                    "Reposición Novela Histórica",
                    "Elena",
                    "Navarro",
                    "Martínez",
                    "967599200",
                    paypal,
                    DateTime.Now.AddDays(-12),
                    225.00m,
                    "Reposición de stock de cara a exámenes",
                    admin,
                    new List<ReposicionItem>()
                );
                repo2.ReposicionItems.Add(new ReposicionItem(repo2, 15, libros[2])); // 15 * 15.00 = 225

                var repo3 = new Reposicion(
                    0,
                    "Reposición Catálogo Terror",
                    "Elena",
                    "Navarro",
                    "Martínez",
                    "967599200",
                    gpay,
                    DateTime.Now.AddDays(-3),
                    220.00m,
                    "Stock para campaña de Halloween",
                    admin,
                    new List<ReposicionItem>()
                );
                repo3.ReposicionItems.Add(new ReposicionItem(repo3, 20, libros[3])); // 20 * 11.00 = 220

                dbcontext.Reposicion.AddRange(repo1, repo2, repo3);
                dbcontext.SaveChanges();
            }
        }
    }
}