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

namespace TD1Tests.Controllers.TypeTypeProduitTests
{
    [TestClass]
    [TestCategory("integration")]
    public class TypeProduitsControllerTests
    {
        private readonly TypeProduitsController _controller;
        private readonly AppDbContext _context;
        private readonly TypeProduitManager _manager;
        private TypeProduit _typeProduitCommun;
        private readonly IMapper _mapper;

        public TypeProduitsControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new AppDbContext(options);
            _manager = new TypeProduitManager(_context);


            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>();
            });
            _mapper = config.CreateMapper();


            _controller = new TypeProduitsController(_mapper, _manager);
        }

        [TestInitialize]
        public void Initialize()
        {
            _context.TypeProduit.RemoveRange(_context.TypeProduit);
            _context.Marques.RemoveRange(_context.Marques);
            _context.TypeProduit.RemoveRange(_context.TypeProduit);
            _context.SaveChanges();

            // Ajouter Marque et TypeTypeProduit
            var marque = new Marque { IdMarque = 1, Nom = "MarqueTest" };
            var typeTypeProduit = new TypeProduit { IdTypeProduit = 1, Nom = "TypeTest" };
            _context.Marques.Add(marque);
            _context.TypeProduit.Add(typeTypeProduit);
            _context.SaveChanges();

            // Ajouter le TypeProduit
            _typeProduitCommun = new TypeProduit
            {
                Nom = "TypeProduitCommun",
            };
            _context.TypeProduit.Add(_typeProduitCommun);
            _context.SaveChanges();
        }


        [TestMethod]
        public void GetTypeProduitTest()
        {
            var result = _controller.GetTypeProduit(_typeProduitCommun.IdTypeProduit).Result;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_typeProduitCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public void NotFoundGetTypeProduitTest()
        {
            var result = _controller.GetTypeProduit(0).Result;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void GetTypeProduitsTest()
        {
            var result = _controller.GetTypeProduits().Result;

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Value.Any());
            Assert.IsTrue(result.Value.Any(p => p.Nom == _typeProduitCommun.Nom));
        }

        [TestMethod]
        public void GetTypeProduitByStringTest()
        {
            var result = _controller.GettypeprosduitByString(_typeProduitCommun.Nom).Result;

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(_typeProduitCommun.Nom, result.Value.Nom);
        }

        [TestMethod]
        public void NotFoundGetTypeProduitByStringTest()
        {
            var result = _controller.GettypeprosduitByString("NonExistentProduct").Result;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void PostTypeProduitTest()
        {
            var TypeProduit = new TypeProduit()
            {
                Nom = "TypeProduitPost"
            };

            var actionResult = _controller.Posttypeprosduit(TypeProduit).Result;

            Assert.IsInstanceOfType(actionResult.Result, typeof(CreatedAtActionResult));
            var created = (CreatedAtActionResult)actionResult.Result;
            var createdTypeProduit = (TypeProduit)created.Value;

            Assert.AreEqual(TypeProduit.Nom, createdTypeProduit.Nom);
        }

        [TestMethod]
        public void DeleteTypeProduitTest()
        {
            var result = _controller.Deletetypeprosduit(_typeProduitCommun.IdTypeProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            var deletedTypeProduit = _context.TypeProduit.Find(_typeProduitCommun.IdTypeProduit);
            Assert.IsNull(deletedTypeProduit);
        }

        [TestMethod]
        public void NotFoundDeleteTypeProduitTest()
        {
            var result = _controller.Deletetypeprosduit(0).Result;

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void UpdateTypeProduitTest()
        {
            var updatedTypeProduit = new TypeProduit()
            {
                IdTypeProduit = _typeProduitCommun.IdTypeProduit,
                Nom = "TypeProduitUpdated",
            };

            var result = _controller.Puttypeprosduit(_typeProduitCommun.IdTypeProduit, updatedTypeProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NoContentResult));

            var fetchedTypeProduit = _context.TypeProduit.Find(_typeProduitCommun.IdTypeProduit);
            Assert.AreEqual(updatedTypeProduit.Nom, fetchedTypeProduit.Nom);
        }

        [TestMethod]
        public void NotFoundUpdateTypeProduitTest()
        {
            var updatedTypeProduit = new TypeProduit()
            {
                IdTypeProduit = 0,
                Nom = "TypeProduitNonExistant"
            };

            var result = _controller.Puttypeprosduit(0, updatedTypeProduit).Result;

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void BadRequestUpdateTypeProduitTest()
        {
            var updatedTypeProduit = new TypeProduit()
            {
                IdTypeProduit = _typeProduitCommun.IdTypeProduit + 1
            };

            _controller.ModelState.AddModelError("Nom", "Required");

            var result = _controller.Puttypeprosduit(_typeProduitCommun.IdTypeProduit, updatedTypeProduit).Result;
            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod]
        public void BadRequestPostTypeProduitTest()
        {
            var TypeProduit = new TypeProduit()
            {
                Nom = null      
            };
            _controller.ModelState.AddModelError("Nom", "Required");
            var actionResult = _controller.Posttypeprosduit(TypeProduit).Result;
            Assert.IsInstanceOfType(actionResult.Result, typeof(BadRequestObjectResult));
        }

    }
}
