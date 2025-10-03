using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Threading.Tasks;
using TD1.Controllers;
using TD1.Mapper;
using TD1.Models;
using TD1.Models.DataManager;
using TD1.Models.EntityFramework;

namespace TD1Tests.Controllers.MarqueTests
{
    [TestClass]
    [TestCategory("integration")]
    public class MarquesControllerTests
    {
        private MarquesController _controller;
        private AppDbContext _context;
        private MarqueManager _manager;
        private IMapper _mapper;
        private Marque _marqueCommun;

        [TestInitialize]
        public async Task Initialize()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new AppDbContext(options);
            _manager = new MarqueManager(_context);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>();
            });
            _mapper = config.CreateMapper();

            _controller = new MarquesController(_mapper, _manager);

            // Nettoyage + insertion des données communes
            _context.Marques.RemoveRange(_context.Marques);
            _context.Produits.RemoveRange(_context.Produits);
            await _context.SaveChangesAsync();

            _marqueCommun = new Marque()
            {
                Nom = "MarqueCommun"
            };
            await _manager.AddAsync(_marqueCommun);
        }
        [TestMethod]
        public async Task GetmarqueTest()
        {
            var result = await _controller.Getmarque(_marqueCommun.IdMarque);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_marqueCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public async Task NotFoundGetmarqueTest()
        {
            var result = await _controller.Getmarque(0);

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task GetmarquesTest()
        {
            var result = await _controller.Getmarques();

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Value.Any());
            Assert.IsTrue(result.Value.Any(m => m.Nom == _marqueCommun.Nom));
        }

        [TestMethod]
        public async Task GetmarqueByStringTest()
        {
            var result = await _controller.GetmarqueByString(_marqueCommun.Nom);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_marqueCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public async Task NotFoundGetmarqueByStringTest()
        {
            var result = await _controller.GetmarqueByString("NonExistentMarque");

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task PostMarqueTest_Entity()
        {
            var marque = new Marque
            {
                Nom = "MarquePost"
            };

            var actionResult = await _controller.Postmarque(marque);

            Assert.IsInstanceOfType(actionResult.Result, typeof(CreatedAtActionResult));
            var created = (CreatedAtActionResult)actionResult.Result;

            var createdMarque = (Marque)created.Value;
            Assert.AreEqual(marque.Nom, createdMarque.Nom);
        }


        [TestMethod]
        public async Task DeletemarqueTest()
        {
            var result = await _controller.Deletemarque(_marqueCommun.IdMarque);

            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            var deletedMarque = await _manager.GetByIdAsync(_marqueCommun.IdMarque);
            Assert.IsNull(deletedMarque.Value);
        }

        [TestMethod]
        public async Task NotFoundDeletemarqueTest()
        {
            var result = await _controller.Deletemarque(0);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task PutmarqueTest()
        {
            var marque = new Marque()
            {
                IdMarque = _marqueCommun.IdMarque,
                Nom = "MarqueUpdated"
            };

            var result = await _controller.Putmarque(_marqueCommun.IdMarque, marque);

            Assert.IsInstanceOfType(result, typeof(NoContentResult));

            var fetchedMarque = await _manager.GetByIdAsync(_marqueCommun.IdMarque);
            Assert.AreEqual(marque.Nom, fetchedMarque.Value.Nom);
        }

        [TestMethod]
        public async Task NotFoundPutmarqueTest()
        {
            var marque = new Marque()
            {
                IdMarque = 0,
                Nom = "MarqueNonExistant"
            };

            var result = await _controller.Putmarque(0, marque);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task BadRequestPutmarqueTest()
        {
            var marque = new Marque()
            {
                IdMarque = _marqueCommun.IdMarque + 1,
                Nom = "MarqueMismatched"
            };

            var result = await _controller.Putmarque(_marqueCommun.IdMarque, marque);

            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod]
        public async Task BadRequestPostmarqueTest()
        {
            // Arrange : création d'une marque invalide (Nom requis manquant)
            var marque = new Marque
            {
                Nom = null
            };

            // Simuler la validation du ModelState
            _controller.ModelState.AddModelError("Nom", "Required");

            // Act : appeler le POST
            var actionResult = await _controller.Postmarque(marque);

            // Assert : vérifier qu'on obtient bien un BadRequest
            Assert.IsInstanceOfType(actionResult.Result, typeof(BadRequestObjectResult));
        }
    }
}
