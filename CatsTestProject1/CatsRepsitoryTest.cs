using Microsoft.EntityFrameworkCore;
// Bruges hvis vi vil teste med database (Entity Framework)

using RESTcats.Models;
// Importerer modeller og repository

using System.Collections.ObjectModel;
// Bruges til ReadOnlyCollection

namespace CatsTestProject1
// Namespace for test projekt
{
    public class CatsRepsitoryTest
    // Testklasse
    {
        private bool useDatabase = false;
        // Bestemmer om vi tester med database eller liste

        private ICatsRepository repo;
        // Interface → vi kan skifte mellem List og Database repository

        public CatsRepsitoryTest()
        // Constructor → kører før hver test
        {
            if (useDatabase) {
                // Hvis vi vil bruge database

                var optionsBuilder = new DbContextOptionsBuilder<CatsDbContext>();
                // Konfigurerer database options

                // https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets

                //optionsBuilder.UseSqlServer(Secrets.ConnectionStringSimply);
                // Connection string til database (udkommenteret)

                // connection string structure
                //   "Data Source=... osv"

                // CatsDbContext _dbContext = new(optionsBuilder.Options);
                // Opretter DbContext

                // clean database table: remove all rows
                //_dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.Cats");
                // Sletter alle rækker i tabellen

                //repo = new CatsRepositoryDatabase(_dbContext);
                // Bruger database repository
            }
            else
            {
                repo = new CatsRepositoryList(includeData: false);
                // Bruger liste repository (in-memory)
            }
        }

        [Fact]
        // Test metode
        public void AddCat_AssignsIdAndStores()
        {
            // Opretter ny kat
            Cat newCat = new Cat { Name = "TestCat", Weight = 3 };

            // Tilføjer kat
            Cat added = repo.AddCat(newCat);

            int firstId = added.Id;

            // Tjekker ID starter ved 1
            Assert.Equal(1, firstId);

            // Tjekker data
            Assert.Equal("TestCat", added.Name);
            Assert.Equal(3, added.Weight);

            // Henter alle katte
            IEnumerable<Cat> all = repo.GetAllCats();

            int countAfterAdd = all.Count();

            // Der skal være 1 kat
            Assert.Equal(1, countAfterAdd);

            // Tilføjer endnu en kat
            Cat secondCat = new Cat { Name = "Second", Weight = 4 };

            Cat addedSecond = repo.AddCat(secondCat);

            // Tjekker ID bliver 2
            Assert.Equal(2, addedSecond.Id);

            // Tjekker at objekterne har fået ID sat
            Assert.Equal(1, newCat.Id);
            Assert.Equal(2, secondCat.Id);
        }

        [Fact]
        public void AddCat_Null_ThrowsArgumentNullException()
        {
            // Tester at null giver exception

            ArgumentNullException ex =
                Assert.Throws<ArgumentNullException>(() => repo.AddCat(null!));

            // Tjekker parameter navn
            Assert.Equal("cat", ex.ParamName);
        }

        [Fact]
        public void GetAllCats_ReturnsReadOnlyCollection()
        {
            // Henter alle katte
            IEnumerable<Cat> all = repo.GetAllCats();

            // Tjekker det er en ReadOnlyCollection
            ReadOnlyCollection<Cat> readOnly =
                Assert.IsType<ReadOnlyCollection<Cat>>(all);

            // Konverterer til liste
            IList<Cat> asList = (IList<Cat>)readOnly;

            // Forsøger at tilføje → skal fejle
            NotSupportedException ex =
                Assert.Throws<NotSupportedException>(() =>
                    asList.Add(new Cat { Name = "X", Weight = 1 }));
        }

        [Fact]
        public void GetCatById_ReturnsCorrectCatOrNull()
        {
            // Tilføjer kat
            repo.AddCat(new Cat { Name = "Cat1", Weight = 2 });

            // Finder kat med ID 1
            Cat? first = repo.GetCatById(1);

            // Må ikke være null
            Assert.NotNull(first);

            // Tjekker ID
            Assert.Equal(1, first!.Id);

            // Finder kat der ikke findes
            Cat? notFound = repo.GetCatById(999);

            // Skal være null
            Assert.Null(notFound);
        }

        [Fact]
        public void RemoveCat_RemovesAndReturns()
        {
            // Opretter kat
            Cat cat = new Cat { Name = "ToRemove", Weight = 2 };

            Cat added = repo.AddCat(cat);

            // Fjerner katten
            Cat? removed = repo.RemoveCat(added.Id);

            // Tjekker den blev fjernet
            Assert.NotNull(removed);

            Assert.Equal(added.Id, removed!.Id);

            // Tjekker den ikke findes længere
            Cat? postLookup = repo.GetCatById(added.Id);
            Assert.Null(postLookup);

            // Tjekker listen er tom
            int remaining = repo.GetAllCats().Count();
            Assert.Equal(0, remaining);
        }

        [Fact]
        public void RemoveCat_NonExistent_ReturnsNull()
        {
            // Fjerner kat der ikke findes
            Cat? removed = repo.RemoveCat(12345);

            // Skal returnere null
            Assert.Null(removed);
        }

        [Fact]
        public void UpdateCat_UpdatesExisting_ReturnsUpdated()
        {
            // Opretter kat
            Cat original = new Cat { Name = "Old", Weight = 2 };

            Cat added = repo.AddCat(original);

            // Ny data
            Cat updatedPayload = new Cat { Name = "NewName", Weight = 5 };

            // Opdaterer
            Cat? updated = repo.UpdateCat(added.Id, updatedPayload);

            // Tjekker resultat
            Assert.NotNull(updated);

            Assert.Equal(added.Id, updated!.Id);
            Assert.Equal("NewName", updated.Name);
            Assert.Equal(5, updated.Weight);

            // Tjekker at repository også er opdateret
            Cat? stored = repo.GetCatById(added.Id);

            Assert.NotNull(stored);
            Assert.Equal("NewName", stored!.Name);
            Assert.Equal(5, stored.Weight);
        }

        [Fact]
        public void UpdateCat_NonExistent_ReturnsNull()
        {
            // Forsøger at opdatere kat der ikke findes
            Cat payload = new Cat { Name = "Whatever", Weight = 1 };

            Cat? updated = repo.UpdateCat(42, payload);

            // Skal returnere null
            Assert.Null(updated);
        }
    }
}