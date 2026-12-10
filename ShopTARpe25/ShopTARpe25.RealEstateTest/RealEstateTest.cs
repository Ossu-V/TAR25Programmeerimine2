using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            // Arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            //Act Siin tuleb kutsuda RealEstate Create meetod esile
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        //teha test, kus otsib ankeeti id alusel, aga seda ei ole andmebaasis
        //tuli vaade, mis ei sobi rakenduse jaoks.
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            //Arrange
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid wrongGuid = Guid.NewGuid();

            //Act
            await Svc<IRealEstateServices>().DetailsAsync(databaseGuid);

            //Assert
            //vastupidist loogikat tuleb kasutada
            Assert.NotEqual(wrongGuid, databaseGuid);
        }

        [Fact]
        public async Task Should_GetByIdRealestate_WhenReturnsEqual()
        {
            //arrange
            //see guid on juba andmebaasis olemas ankeedi juures
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            //kui vajutad nupule, siis see guid saadetakse andmebaasi, mida võrreldakse
            Guid guid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");

            //act
            await Svc<IRealEstateServices>().DetailsAsync(guid);

            //assert
            Assert.Equal(databaseGuid, guid);
        }

        //kustutamise meetotit on vaja testida. Andmebaasis on ankeet, mida 
        //tahan ära kustutada
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //arrange
            //vaja oleks mockida ankeeti e teha meetod, kus on nakeedi andmed
            RealEstateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id);

            //assert
            //võrdlen Id-sid, kas kustutasin selle ära, mis oli andmebaasis
            Assert.Equal(addRealEstate.Id, deleteRealEstate.Id);
        }

        //mul on kaks ankeeti loodud ja ühe kustutan ära
        //assertis võrdlen, kas need kaks on ühesugused
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealestate()
        {
            //arrange
            var dto = MockRealEstateData();

            //act 
            var realEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var realEstate2 = await Svc<IRealEstateServices>().Create(dto);

            var result = await Svc<IRealEstateServices>().Delete((Guid)realEstate2.Id);

            //assert
            Assert.NotEqual(realEstate1.Id, result.Id);
        }

        //uuendab andmeid
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            //arrange
            var guid = new Guid("d3661e93-4701-40a7-9770-ef18cd3a3253");

            RealEstateDto dto = MockRealEstateData();

            RealEstateDto domain = new();

            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "Update Location";
            domain.RoomNumber = 5;
            domain.BuildingType = "Villa";
            domain.CreatedAt = DateTime.UtcNow;
            domain.ModifiedAt = DateTime.UtcNow;

            //act
            await Svc<IRealEstateServices>().Update(dto);

            //assert, 5tk teha
            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //Võrrelda RoomNumbrit ja kasutada DoesNotMatch
            //DoesNotMatch tahab string andmetüüpe
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);
        }

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2
            RealEstateDto dto = MockRealEstateData2();
            RealEstateDto updateDto = MockRealEstateDataUpdate();

            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.DoesNotMatch(createRealEstate.Address, result.Address);
            Assert.NotEqual(createRealEstate.ModifiedAt, result.ModifiedAt);
        }

        //kasutame ankeeti, kus kõik andmed on NULL
        //tuleb kasutada Create ja Update ära
        [Fact]
        public async Task ShouldNot_UpdateRealEstate_WhenDidNotUpdateData()
        {
            //arrange
            //kasutate MockRealEstateData meetodit, kus on andmed
            //tuleb kasutada Create meetodit, et andmed luua
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nullDto = MockNullRealEstateData();

            //tuleb teha uus meetod nimega MockNullRealEstateData(),
            //kus on tühjad andmed e null või ""
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(nullDto);

            //assert
            //toimub võrdlemine, et andmed ei ole võrdsed
            Assert.NotEqual(createRealEstate.Id, result.Id);
            Assert.NotEqual(createRealEstate.Address, result.Address);
        }

        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativeArea_WhenAreaIsNegative()
        {
            // Arrange
            RealEstateDto dto = MockNegativeRealEstateAreaData();

            //Act
            var NegativeArea = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            //kontrollime, et kas loodude kinnsvara objekt aksepteerib negatiivset pindala
            Assert.NotNull(NegativeArea);
        }

        //test kontrollib, et kas RealEstate kustutamisel kaob ankeet süsteemist
        //tuleb kasutada Assertis Equal ja NULL
        [Fact]
        public async Task Should_RemoveRealEstateDromDatabase_WhenDelete()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id);
            var getRealEstate = await Svc<IRealEstateServices>().DetailsAsync((Guid)addRealEstate.Id);

            //assert
            Assert.Equal(addRealEstate.Id, deleteRealEstate.Id);
            Assert.Null(getRealEstate);
        }

        //test kontrollib, et RealEstate RoomNumber'i uuendamisel muutuks see DB's ära
        [Fact]
        public async Task Should_UpdateRealEstateRoomNumber_WhenUpdateNr()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //loo täiesti uus DTO uuendamiseks, kus tracking viga ei teki
            RealEstateDto updateDto = MockRealEstateDataUpdate();
            //uuendame ainult RoomNumber muutujat

            //act
            updateDto.RoomNumber = 10;
            //kasutame Create'i, et vältida viga
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(createRealEstate.RoomNumber, result.RoomNumber);
        }

        //kontrollime, kas ModifiedAt muutub peale uuendamist
        [Fact]
        public async Task ShouldUpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            //lühem viis kuidas arrange teha
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var update = await Svc<IRealEstateServices>().Update(MockRealEstateData2());

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }

        [Fact]
        public async Task Should_TestRealEstate_WhenTest()
        {
            //arrange
            var dto = MockRealEstateData();
            var create = await Svc<IRealEstateServices>().Create(dto);

            //act
            var update = await Svc<IRealEstateServices>().Update(MockRealEstateDataUpdate());

            //assert
            Assert.NotNull(update);
            Assert.Null(dto.Id);
            Assert.Equal("Woodland", update.Address);
            Assert.NotEqual(create.Address, update.Address);
            await Assert.ThrowsAsync<ArgumentNullException>(() => Svc<IRealEstateServices>().Delete(Guid.NewGuid()));
            Assert.InRange((double)update.Area, 10, 500);
        }

        //[Fact]
        //public async Task ShouldNot_CreateRealEstate_WhenRequiredDataIsNull()
        //{
        //    // Arrange
        //    RealEstateDto dto = new()
        //    {
        //        Area = 50,
        //        Address = null,
        //        RoomNumber = 1,
        //        BuildingType = null,
        //    };
        //    await Assert.ThrowsAsync<DbUpdateException>(async () =>
        //    await Svc<IRealEstateServices>().Create(dto));
        //}

        [Fact]
        public async Task Should_CreateRealEstate_WhenAreaIsInRange()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();

            // Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.InRange(result.Area.Value, 1, 1000);
        }

        //teha test, kus kogu ankeedis on väärtused null ja lisada andmebaasi
        //NotNull
        [Fact]
        public async Task ShouldAddData_AddEmptyRealEstate()
        {
            // Arrange
            RealEstateDto dto = MockNullRealEstateData();

            // Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.NotNull(result);
        }

        //test kus alguses tehakse create ja siis detailAsync 
        [Fact]
        public async Task Should_ReturnRealEstate_WhenCorrectDataDetailAsync()
        {
            //Arrange
            var dto = MockRealEstateData();

            //Act
            var create = await Svc<IRealEstateServices>().Create(dto);
            var detail = await Svc<IRealEstateServices>().DetailsAsync((Guid)create.Id);

            //Assert
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Area, detail.Area);
            Assert.Equal(create.Address, detail.Address);
            Assert.Equal(create.RoomNumber, detail.RoomNumber);
            Assert.Equal(create.BuildingType, detail.BuildingType);
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataIsValid()
        {
            //Arrange
            var dto = MockRealEstateData();

            //Act
            var create = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.IsType<int>(create.RoomNumber);
            Assert.IsType<string>(create.Address);
            Assert.IsType<DateTime>(create.CreatedAt);
        }

        [Fact]
        public async Task Should_DeleteRealEstateImages_WhenDeleteRealEstate()
        {
            //Arrange
            var dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            var db = Svc<ShopTARpe25Context>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 1, 2, 3, 4 }
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "livingRoom.jpg",
                ImageData = new byte[] { 5, 6, 7, 8 }
            });
            await db.SaveChangesAsync();

            //Act
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //Assert
            var leftovers = db.FileToDatabases.
                Where(x => x.RealEstateId == created.Id)
                .ToList();

            Assert.Empty(leftovers);
        }

        //kasutada Theory, kaks inlinedatat: Tartu, 2; Tallinn, 4
        //Should_NotFindRealEstate_AfterDelete
        [Theory]
        [InlineData("Tallinn", 4)]
        [InlineData("Tartu", 2)]
        public async Task Should_NotFindRealEstate_AfterDelete(
            string address,
            int roomNumber)
        {
            //Arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    RoomNumber = roomNumber,
                    Address = address,
                    BuildingType = "House",
                });


            //Act
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);
            var result = await Svc<IRealEstateServices>().DetailsAsync((Guid)created.Id);

            //Assert
            Assert.Null(result);
        }

        //Theory
        //Uuendamisel salvestatakse uued väärtused
        [Theory]
        [InlineData("Pärnu", 3, 90.0)]
        [InlineData("Viljandi", 5, 140.0)]
        public async Task Should_UpdateRealEstate_IfNewValues(
            string newAddress,
            int newRoomNumber,
            double newArea)
        {
            //Arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    RoomNumber = 1,
                    Address = "Tallinn",
                    BuildingType = "Apartment"
                });

            var updateDto = new RealEstateDto
            { 
                //Id = created.Id,
                Area = newArea,
                RoomNumber = newRoomNumber,
                Address = newAddress,
                BuildingType = "House",
                CreatedAt = created.CreatedAt
            };

            //Act
            var update = await Svc<IRealEstateServices>().Update(updateDto);

            //Assert
            //Assert.Equal(created.Id, update.Id);
            Assert.Equal(newAddress, update.Address);
            Assert.Equal(newRoomNumber, update.RoomNumber);
            Assert.Equal(newArea, update.Area);
        }

        //Kustutamisel tagastatakse kustutatud kinnisvara
        //Milleks Theory testi vaja?
        //Selleks, et mitut andmerida korraga testida
        [Theory]
        [InlineData("Haapsalu", 2)]
        [InlineData("Rakvere", 4)]
        public async Task Should_ReturnDeletedRealEstate_WhenDeleteById(
            string address,
            int roomNumber)
        {
            //Arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 68.0,
                    RoomNumber = roomNumber,
                    Address = address,
                    BuildingType = "House"
                });

            //Act
            var deleted = await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //Assert
            Assert.NotNull(deleted);
            Assert.Equal(created.Id, deleted.Id);
            Assert.Equal(address, deleted.Address);
            Assert.Equal(roomNumber, deleted.RoomNumber);
        }

        //Theory
        //See loob kinnisvara, leiab selle, uuendab välju, kontrollib muutunud väärtusi
        //ja kustutab objekti
        [Theory]
        [InlineData("Tallinn", "Pärnu", 2, 4, 65.5, 120.0)]
        [InlineData("Tartu", "Viljandi", 3, 5, 80.0, 145.5)]
        [InlineData("Rakvere", "Haapsalu", 1, 2, 45.0, 70.0)]
        public async Task Should_CreateFindUpdateDeleteRealEstate(
            string ogAddress,
            string updateAddress,
            int ogRoomNumber,
            int updateRoomNumber,
            double ogArea,
            double updateArea)
        {
            //Arrange
            var dto = new RealEstateDto
            {
                Area = ogArea,
                RoomNumber = ogRoomNumber,
                Address = ogAddress,
                BuildingType = "House"
            };

            //Act, loo ja leia objekt
            var created = await Svc<IRealEstateServices>().Create(dto);
            var found = await Svc<IRealEstateServices>().DetailsAsync((Guid)created.Id);

            var updateDto = new RealEstateDto
            {
                Id = created.Id,
                Area = updateArea,
                RoomNumber = updateRoomNumber,
                Address = updateAddress,
                BuildingType = "House",
                CreatedAt = created.CreatedAt
            };

            //uuendamine ja uue objekti leidmine
            var update = await Svc<IRealEstateServices>().Update(updateDto);
            var foundAfterUpdate = await Svc<IRealEstateServices>().DetailsAsync((Guid)update.Id);

            var delete = await Svc<IRealEstateServices>().Delete((Guid)created.Id);
            var foundAfterDelete = await Svc<IRealEstateServices>().DetailsAsync((Guid)created.Id);

            //Assert
            //Loomine ja leidmine 6
            Assert.NotNull(created);
            Assert.NotNull(found);
            Assert.Equal(created.Id, found.Id);
            Assert.Equal(ogAddress, found.Address);
            Assert.Equal(ogRoomNumber, found.RoomNumber);
            Assert.Equal(ogArea, found.Area);

            //Uuendamine 8 
            Assert.NotNull(update);
            Assert.Equal(created.Id, update.Id);

            Assert.NotEqual(ogAddress, update.Address);
            Assert.Equal(updateAddress, update.Address);

            Assert.NotEqual(ogRoomNumber, update.RoomNumber);
            Assert.Equal(updateRoomNumber, update.RoomNumber);

            Assert.NotEqual(ogArea, update.Area);
            Assert.InRange(update.RoomNumber, 1, 20);

            //Uuesti D-st lugemine 4
            Assert.NotNull(foundAfterDelete);
            Assert.Equal(updateAddress, foundAfterDelete.Address);
            Assert.Equal(updateRoomNumber, foundAfterDelete.RoomNumber);
            Assert.Equal(updateArea, foundAfterDelete.Area);

            //Kustutamine DB-st 3 
            Assert.NotNull(delete);
            Assert.Equal(created.Id, delete.Id);
            Assert. Null(foundAfterDelete);
        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Address = "TestAddress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 120.00,
                Address = "Sample Address",
                RoomNumber = 8,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 100.00,
                Address = "Woodland",
                RoomNumber = 2,
                BuildingType = "Hideout",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockNullRealEstateData()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }

        private RealEstateDto MockNegativeRealEstateAreaData()
        {
            return new RealEstateDto
            {
                Area = -10,
                Address = "Negative location",
                RoomNumber = 8,
                BuildingType = "Negative",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };
        }
    }
}