using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using TD1.Controllers;
using TD1.Mapper;
using TD1.Models;   
using TD1.Models.DataManager;
using TD1.Models.DTO;
using TD1.Models.EntityFramework;
    
namespace TD1Tests.Controllers.ProduitTests
{
    [TestClass]
    [TestCategory("integration")]
    public class ProduitsControllerTests
    {
        private readonly ProduitsController _controller;
        private readonly AppDbContext _context;
        private readonly ProduitManager _manager;
        private Produit _produitCommun;
        private readonly IMapper _mapper;

        public ProduitsControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new AppDbContext(options);
            _manager = new ProduitManager(_context);


            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>();
            });
            _mapper = config.CreateMapper();


            _controller = new ProduitsController(_mapper, _manager);
        }

        [TestInitialize]
        public void Initialize()
        {
            _context.Produits.RemoveRange(_context.Produits);
            _context.Marques.RemoveRange(_context.Marques);
            _context.TypeProduit.RemoveRange(_context.TypeProduit);
            _context.SaveChanges();

            // Ajouter Marque et TypeProduit
            var marque = new Marque { IdMarque = 1, Nom = "MarqueTest" };
            var typeProduit = new TypeProduit { IdTypeProduit = 1, Nom = "TypeTest" };
            _context.Marques.Add(marque);
            _context.TypeProduit.Add(typeProduit);
            _context.SaveChanges();

            // Ajouter le produit
            _produitCommun = new Produit
            {
                Nom = "ProduitCommun",
                Description = "Description commune",
                NomPhoto = "superbe chaise standard",
                IdMarque = marque.IdMarque,
                IdTypeProduit = typeProduit.IdTypeProduit
            };
            _context.Produits.Add(_produitCommun);
            _context.SaveChanges();
        }


        [TestMethod]
        public void GetProduitTest()
        {
            var result = _controller.GetProduit(_produitCommun.IdProduit).Result;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_produitCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public void NotFoundGetProduitTest()
        {
            var result = _controller.GetProduit(0).Result;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void GetProduitsTest()
        {
            var result = _controller.GetProduits().Result;

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Value.Any());
            Assert.IsTrue(result.Value.Any(p => p.Nom == _produitCommun.Nom));
        }

        [TestMethod]
        public void GetProduitByStringTest()
        {
            var result = _controller.GetProduitByString(_produitCommun.Nom).Result;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_produitCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public void NotFoundGetProduitByStringTest()
        {
            var result = _controller.GetProduitByString("NonExistentProduct").Result;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void PostProduitTest()
        {
            var produit = new ProduitPostDTO()
            {
                Nom = "ProduitPost",
                Marque = "salut",
                Type = "test",
            };

            var actionResult = _controller.PostProduit(produit).Result;

            Assert.IsInstanceOfType(actionResult.Result, typeof(CreatedAtActionResult));
            var created = (CreatedAtActionResult)actionResult.Result;
            var createdProduit = (Produit)created.Value;

            Assert.AreEqual(produit.Nom, createdProduit.Nom);
        }

        [TestMethod]
        public void DeleteProduitTest()
        {
            var result = _controller.DeleteProduit(_produitCommun.IdProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            var deletedProduit = _context.Produits.Find(_produitCommun.IdProduit);
            Assert.IsNull(deletedProduit);
        }

        [TestMethod]
        public void NotFoundDeleteProduitTest()
        {
            var result = _controller.DeleteProduit(0).Result;

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void UpdateProduitTest()
        {
            var updatedProduit = new Produit()
            {
                IdProduit = _produitCommun.IdProduit,
                Nom = "ProduitUpdated",
                Description = "DescriptionUpdated",
                NomPhoto = "superbe chaise blanche",
                IdMarque = 1,
                IdTypeProduit = 1,
            };

            var result = _controller.PutProduit(_produitCommun.IdProduit, updatedProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NoContentResult));

            var fetchedProduit = _context.Produits.Find(_produitCommun.IdProduit);
            Assert.AreEqual(updatedProduit.Nom, fetchedProduit.Nom);
            Assert.AreEqual(updatedProduit.Description, fetchedProduit.Description);
            Assert.AreEqual(updatedProduit.IdMarque, fetchedProduit.IdMarque);
        }

        [TestMethod]
        public void NotFoundUpdateProduitTest()
        {
            var updatedProduit = new Produit()
            {
                IdProduit = 0,
                Nom = "ProduitNonExistant",
                Description = "DescriptionNonExistant",
                NomPhoto = "superbe chaise invisible",
                IdMarque = 1,
                IdTypeProduit = 1,
            };

            var result = _controller.PutProduit(0, updatedProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void BadRequestUpdateProduitTest()
        {
            var updatedProduit = new Produit()
            {
                IdProduit = _produitCommun.IdProduit + 1,
                Description = "DescriptionUpdated",
                NomPhoto = "superbe chaise violette",
                IdMarque = 2,
                IdTypeProduit = 2,
            };

            _controller.ModelState.AddModelError("Nom", "Required");

            var result = _controller.PutProduit(_produitCommun.IdProduit, updatedProduit).Result;
            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod]
        public void BadRequestPostProduitTest()
        {
            var produit = new ProduitPostDTO()
            {
                Marque = "salut",
                Type = "test",
            };
            _controller.ModelState.AddModelError("Nom", "Required");
            var actionResult = _controller.PostProduit(produit).Result;
            Assert.IsInstanceOfType(actionResult.Result, typeof(BadRequestObjectResult));
        }

        [TestMethod]
        public void TestGetProduitsFilterOK()
        {

            var result = _controller.GetProduitFilters("ProduitCommun",1,1).Result;
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestGetProduitsFilterFail()
        {

            var result = _controller.GetProduitFilters("nonexistant", 1, 1).Result;
            Assert.IsInstanceOfType(result.Result, typeof(NoContentResult));
        }

    }
}
