<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Text;

namespace LibaryTest
{
    public class LibaryTest
    {
    }
}
=======
﻿using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using System.Reflection.PortableExecutable;

namespace ShopTARpe25.LibaryTest
{
    // Isolatsiooni selgitus:
    // Iga testi käivitamisel loob TestBase konstruktor uue ServiceProvider-i ja uue
    // unikaalse Guid-nimega mälupõhise andmebaasi (InMemoryDatabase), seega testid üksteist ei sega.
    public class LibaryTest : TestBase
    {
        // X1: lisab uue raamatu ja kontrollib, et see salvestus ning IsAvailable on true
        [Fact]
        public void Should_AddBook_WhenAddBookData()
        {
            // Arrange
            MockLibraryData(); // Loome mälubaasi algandmed (Raamatud A, B, C, Lugeja A, Laenutus)
            BookDto dto = MockBookData(); // Valmistame ette uue raamatu andmed

            // Act
            // Kuna AddBook on void-meetod (ei tagasta lisatud raamatut), peame selle ise nimekirjast üles otsima
            Svc<ILibaryServices>().AddBook(dto);

            // GetAllBooks() toob kõik raamatud.
            // FirstOrDefault(...) otsib nimekirjast esimese raamatu, mille pealkiri klapib (kui ei leia, tagastab null)
            var result = Svc<ILibaryServices>().GetAllBooks()
                .FirstOrDefault(x => x.Title == dto.Title);

            // Assert
            Assert.NotNull(result); // Kontrollime, et raamat leiti andmebaasist üles (ei ole null)
            Assert.Equal("Puhas kood", result.Title);
            Assert.True(result.IsAvailable); // Kontrollime, et uus raamat märgiti automaatselt vabaks (true)
        }

        // X2: otsib raamatuid aasta 2020 järgi - peab leidma Raamat A ja Raamat C, aga mitte Raamat B (2010)
        [Fact]
        public void Should_GetBooksByYear_WhenYearIs2020()
        {
            // Arrange
            MockLibraryData();

            // Act
            // .ToList() teeb päringu tulemusest tavalise listi, et saaksime lugeda mitu elementi seal on (.Count)
            var result = Svc<ILibaryServices>().GetBooksByYear(2020).ToList();

            // Assert
            Assert.Equal(2, result.Count); // Aastast 2020 peab olema täpselt 2 raamatut
            // Assert.Contains kontrollib, kas nimekirjas leidub element, mis vastab tingimusele
            Assert.Contains(result, x => x.Title == "Tarkvara testimine"); // Raamat A on sees
            Assert.Contains(result, x => x.Title == "Veebirakendused");   // Raamat C on sees
            // Assert.DoesNotContain kontrollib, et seda raamatut tulemuste hulgas EI OLE
            Assert.DoesNotContain(result, x => x.Title == "Andmebaaside alused"); // Raamat B (2010) jäi välja
        }

        // X3: otsib raamatut pealkirja järgi ja kontrollib, et olematu pealkirjaga tuleb tühi vastus
        [Fact]
        public void Should_GetBookByTitle_WhenTitleExistsOrMissing()
        {
            // Arrange
            MockLibraryData();

            // Act
            var found = Svc<ILibaryServices>().GetBooksByTitle("Andmebaaside alused");
            var missing = Svc<ILibaryServices>().GetBooksByTitle("Olematu raamat");

            // Assert
            // Assert.Single kontrollib, et nimekirjas on täpselt 1 vaste
            Assert.Single(found);
            // Assert.Empty kontrollib, et nimekiri on täiesti tühi (0 elementi)
            Assert.Empty(missing);
        }

        // X4: kontrollib aktiivseid laenutusi (kus ReturnDate on null)
        // Märkus: eraldi GetActiveLoans() meetodit teenuses pole, testime GetLoansByReader ja GetBorrowedBooks loogikat
        [Fact]
        public void Should_FindActiveLoans_WhenReturnDateIsNull()
        {
            // Arrange
            MockLibraryData();
            // Võtame otse andmebaasi konteksti (db), et saaksime testandmetest kätte lugeja ja raamatu ID-d
            var db = Svc<ShopTARpe25Context>();

            // First(...) võtab esimese sobiva objekti (kasutame seda siis, kui teame kindlalt, et see on olemas)
            var reader = db.Readers.First(x => x.Email == "kati.kask@example.test");
            var bookA = db.Books.First(x => x.Title == "Tarkvara testimine");

            // Lisame lugejale võrdluseks ühe juba tagastatud laenutuse (ReturnDate ei ole null),
            // et kontrollida, kas tagastatud laenutus jäetakse aktiivsete hulgast välja
            db.Loans.Add(new Loan
            {
                Id = Guid.NewGuid(),
                BookId = bookA.Id,
                ReaderId = reader.Id,
                LoanDate = DateTime.Now.AddDays(-10),
                ReturnDate = DateTime.Now.AddDays(-2)
            });
            db.SaveChanges();

            // Act
            var readerLoans = Svc<ILibaryServices>().GetLoansByReader(reader.Id);
            // .Where(...) filtreerib välja ainult need laenutused, mis on veel tagastamata (ReturnDate == null)
            var activeLoans = readerLoans.Where(x => x.ReturnDate == null).ToList();
            var borrowedBooks = Svc<ILibaryServices>().GetBorrowedBooks().ToList();

            // Assert
            Assert.Single(activeLoans); // Lugejal on ainult 1 aktiivne laenutus (tagastatud laenutust siin pole)
            Assert.Single(borrowedBooks); // Välja laenutatud raamatuid on samuti ainult 1
            Assert.Equal("Andmebaaside alused", borrowedBooks[0].Title);
        }

        // X5: muudab raamatu pealkirja ja kontrollib, et uus pealkiri jäi andmebaasi alles
        [Fact]
        public void Should_UpdateBookTitle_WhenNewTitleGiven()
        {
            // Arrange
            MockLibraryData();
            // Otsime üles Raamatu A, et saada kätte tema unikaalne Id, mida UpdateBookTitle meetod nõuab
            var bookA = Svc<ILibaryServices>().GetAllBooks()
                .First(x => x.Title == "Tarkvara testimine");
            string newTitle = "Tarkvara testimine 2";

            // Act
            Svc<ILibaryServices>().UpdateBookTitle(bookA.Id, newTitle);

            // Loeme raamatu uuesti andmebaasist Id järgi, et veenduda muudatuse salvestumises
            var updatedBook = Svc<ILibaryServices>().GetAllBooks()
                .First(x => x.Id == bookA.Id);

            // Assert
            Assert.Equal(newTitle, updatedBook.Title);
            Assert.NotEqual("Tarkvara testimine", updatedBook.Title);
        }

        // X6: tagastab raamatu - ReturnDate saab väärtuse ja raamat muutub uuesti vabaks (IsAvailable = true)
        [Fact]
        public void Should_ReturnBook_WhenBookIsReturned()
        {
            // Arrange
            MockLibraryData();
            var db = Svc<ShopTARpe25Context>();
            // Otsime välja laenutatud Raamatu B
            var bookB = db.Books.First(x => x.Title == "Andmebaaside alused");

            // Act
            Svc<ILibaryServices>().ReturnBook(bookB.Id);

            // Otsime andmebaasist üles selle raamatu laenutuse kirje ja raamatu enda
            var loan = db.Loans.First(x => x.BookId == bookB.Id);
            // .Find(id) otsib andmebaasist objekti primaarvõtme (Id) järgi
            var updatedBook = db.Books.Find(bookB.Id);

            // Assert
            Assert.NotNull(loan.ReturnDate); // Tagastamiskuupäev ei tohi enam null olla
            Assert.True(updatedBook.IsAvailable); // Raamat peab olema uuesti saadaval (true)
        }

        // X7: lisab uue lugeja ja kontrollib, et ta on päringuga leitav
        [Fact]
        public void Should_AddReader_WhenAddReaderData()
        {
            // Arrange
            MockLibraryData();

            // Act
            Svc<ILibaryServices>().AddReader("Mati Maasikas", "mati@example.test");

            // Otsime lugejate nimekirjast e-posti järgi, kas uus lugeja salvestus
            var reader = Svc<ILibaryServices>().GetAllReaders()
                .FirstOrDefault(x => x.Email == "mati@example.test");

            // Assert
            Assert.NotNull(reader);
            Assert.Equal("Mati Maasikas", reader.FullName);
        }

        // X8: kustutab raamatu andmebaasist
        // Märkus: praegune DeleteBook kustutab raamatu koos laenutustega (puudub aktiivse laenutuse keeld)
        [Fact]
        public void Should_DeleteBook_WhenDeleteById()
        {
            // Arrange
            MockLibraryData();
            // Otsime üles nii seoseta Raamatu A kui ka laenutuses oleva Raamatu B
            var bookA = Svc<ILibaryServices>().GetAllBooks()
                .First(x => x.Title == "Tarkvara testimine");
            var bookB = Svc<ILibaryServices>().GetAllBooks()
                .First(x => x.Title == "Andmebaaside alused");

            // Act
            Svc<ILibaryServices>().DeleteBook(bookA.Id);
            Svc<ILibaryServices>().DeleteBook(bookB.Id);

            // Kasutame FirstOrDefault-i, sest pärast kustutamist peab tulemus olema null
            // (tavaline First viskaks vea, kui objekti ei leita)
            var deletedA = Svc<ILibaryServices>().GetAllBooks().FirstOrDefault(x => x.Id == bookA.Id);
            var deletedB = Svc<ILibaryServices>().GetAllBooks().FirstOrDefault(x => x.Id == bookB.Id);

            // Assert
            Assert.Null(deletedA); // Kinnitame, et Raamat A on kustutatud
            Assert.Null(deletedB); // Kinnitame, et Raamat B on kustutatud
        }

        // Abimeetod, mis täidab mälubaasi ülesandes nõutud algandmetega
        // (Raamat A, Raamat B, Raamat C, Lugeja A ja aktiivne laenutus)
        private void MockLibraryData()
        {
            var db = Svc<ShopTARpe25Context>();

            var bookA = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            var bookB = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };
            var bookC = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };
            var readerA = new Reader
            {
                Id = Guid.NewGuid(),
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };
            var loan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = bookB.Id,
                ReaderId = readerA.Id,
                LoanDate = DateTime.Now.AddDays(-5),
                ReturnDate = null // null tähendab, et raamat on endiselt lugeja käes (aktiivne laenutus)
            };
            // AddRange lisab mitu raamatut korraga andmebaasi
            db.Books.AddRange(bookA, bookB, bookC);
            db.Readers.Add(readerA);
            db.Loans.Add(loan);
            db.SaveChanges(); // Salvestab kõik muudatused ajutisse mälubaasi
        }
        // Abimeetod uue raamatu DTO loomiseks (kasutatakse testis X1)
        private BookDto MockBookData()
        {
            return new BookDto
            {
                Title = "Puhas kood",
                Author = "Robert Martin",
                PublishedYear = 2008
            };
        }
    }
}
>>>>>>> d1eaad466b8ff78c7fb0f94c5c9200a6a4b6ee4e
