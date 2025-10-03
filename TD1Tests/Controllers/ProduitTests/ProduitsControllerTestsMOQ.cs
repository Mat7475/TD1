using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TD1.Controllers;
using TD1.Mapper;
using TD1.Models;
using TD1.Models.DataManager;
using TD1.Models.DTO;
using TD1.Models.EntityFramework;
using TD1.Models.Repository;

namespace TD1Tests.Controllers.ProduitTests
{
    [TestClass]
    [TestCategory("unit")]
    public class ProduitsControllerMoqTests
    {
        private Mock<IProduitRepository> _mockRepo;
        private ProduitsController _controller;
        private Produit _produitCommun;
        private IMapper _mapper;

        [TestInitialize]
        public void Initialize()
        {
            // Création du mock du repository
            _mockRepo = new Mock<IProduitRepository>();

            // Création du produit de référence
            _produitCommun = new Produit
            {
                IdProduit = 1,
                Nom = "ProduitDefault",
                Description = "Description par défaut",
                NomPhoto = "superbe chaise standard",
                IdMarque = 1,
                IdTypeProduit = 1,
            };

            // Configuration AutoMapper avec ton profil existant
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>(); 
            });
            _mapper = config.CreateMapper();

            // Injection dans le controller
            _controller = new ProduitsController(
                _mapper,    // AutoMapper réel
                _mockRepo.Object
            );
        }
        [TestMethod]
        public async Task GetProduitTest()
        {

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(_produitCommun);

            ActionResult<ProduitDetailDto> result = await _controller.GetProduit(1);

            Assert.IsNotNull(result.Value);
            Assert.IsInstanceOfType(result.Value, typeof(ProduitDetailDto));
            Assert.AreEqual(_produitCommun.Nom, result.Value.Nom);
            Assert.AreEqual(_produitCommun.IdProduit, result.Value.IdProduit);
        }

        [TestMethod()]
        public void NotFoundGetProduitTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIdAsync(0))
                     .ReturnsAsync(new ActionResult<Produit>((Produit?)null));
            // Act
            ActionResult<ProduitDetailDto> result = _controller.GetProduit(0).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task GetAllProduitsTest_AutoMapper()
        {
            // Arrange
            var produitsList = new List<Produit>
            {
                _produitCommun,
                new Produit
                {
                    IdProduit = 2,
                    Nom = "ProduitSecondaire",
                    Description = "Deuxième produit",
                    NomPhoto = "photo2.jpg",
                    IdMarque = 2,
                    IdTypeProduit = 2,
                }
            };

            // Mock du repository → retourne la liste de produits
            _mockRepo.Setup(repo => repo.GetAllAsync())
                     .ReturnsAsync(produitsList);

            // Act
            ActionResult<IEnumerable<ProduitDto>> result = await _controller.GetProduits();

            // Assert
            Assert.IsNotNull(result.Value);
            var resultList = result.Value.ToList();
            Assert.AreEqual(2, resultList.Count);
            Assert.AreEqual("ProduitDefault", resultList[0].Nom);
            Assert.AreEqual("ProduitSecondaire", resultList[1].Nom);
        }


        [TestMethod()]
        public void GetProduitByStringTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByStringAsync("ProduitDefault"))
                     .ReturnsAsync(new ActionResult<Produit>(_produitCommun));
            // Act
            ActionResult<Produit> result = _controller.GetProduitByString("ProduitDefault").GetAwaiter().GetResult();
            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Value, typeof(Produit));
            Assert.AreEqual(_produitCommun.Nom, result.Value.Nom);
        }

        [TestMethod()]
        public void NotFoundGetProduitByStringTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByStringAsync("NonExistentProduct"))
                     .ReturnsAsync(new ActionResult<Produit>((Produit?)null));
            // Act
            ActionResult<Produit> result = _controller.GetProduitByString("NonExistentProduct").GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void PostProduitTestMoq()
        {
            // Arrange
            var newProduitDTO = new ProduitPostDTO
            {
                Nom = "NouveauProduit",
                Marque = "salut",
                Type = "test",
            };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Produit>()))
                     .Returns(Task.CompletedTask)
                     .Verifiable();

            // Act
            var result = _controller.PostProduit(newProduitDTO).GetAwaiter().GetResult();

            // Assert
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdAtActionResult);
            Assert.AreEqual("GetByID", createdAtActionResult.ActionName);
            Assert.AreEqual(newProduitDTO.Nom, ((Produit)createdAtActionResult.Value).Nom);

            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Produit>()), Times.Once);
        }


        [TestMethod()]
        public void PutProduitTestMoq()
        {
            // Arrange
            var existingProduit = new Produit
            {
                IdProduit = 1,
                Nom = "ProduitDefault",
                Description = "Description par défaut",
                NomPhoto = "superbe chaise standard",
                IdMarque = 1,
                IdTypeProduit = 1,
            };
            var updatedProduit = new Produit
            {
                IdProduit = 1,
                Nom = "ProduitMisAJour",
                Description = "Description mise à jour",
                NomPhoto = "chaise_mise_a_jour.jpg",
                IdMarque = 1,
                IdTypeProduit = 1,
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Produit>(existingProduit));
            _mockRepo.Setup(repo => repo.UpdateAsync(existingProduit, updatedProduit))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // Act
            var result = _controller.PutProduit(1, updatedProduit).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.UpdateAsync(existingProduit, updatedProduit), Times.Once);
        }

        [TestMethod()]
        public void DeleteProduitTestMoq()
        {
            // Arrange
            var produitToDelete = new Produit
            {
                IdProduit = 1,
                Nom = "ProduitDefault",
                Description = "Description par défaut",
                NomPhoto = "superbe chaise standard",
                IdMarque = 1,
                IdTypeProduit = 1,
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Produit>(produitToDelete));
            _mockRepo.Setup(repo => repo.DeleteAsync(produitToDelete))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // Act
            var result = _controller.DeleteProduit(1).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.DeleteAsync(produitToDelete), Times.Once);
        }

        [TestMethod()]
        public void NotFoundDeleteProduitTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIdAsync(999))
                     .ReturnsAsync(new ActionResult<Produit>((Produit?)null));
            // Act
            var result = _controller.DeleteProduit(999).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void BadRequestPutProduitTestMoq()
        {
            // Arrange
            var updatedProduit = new Produit
            {
                IdProduit = 2, // ID différent de celui passé en paramètre
                Nom = "ProduitMisAJour",
                Description = "Description mise à jour",
                NomPhoto = "chaise_mise_a_jour.jpg",
                IdMarque = 1,
                IdTypeProduit = 1,
            };
            // Act
            var result = _controller.PutProduit(1, updatedProduit).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod()]
        public void BadRequestPostProduitTestMoq()
        {
            // Arrange
            var newProduitDTO = new ProduitPostDTO
            {
                Nom = "",
                Marque = "salut",
                Type = "test",
            };

            // Ajouter une erreur de validation manuellement
            _controller.ModelState.AddModelError("Nom", "Le nom est requis");

            // Act
            var result = _controller.PostProduit(newProduitDTO).GetAwaiter().GetResult();

            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }


        [TestMethod()]
        public void NotFoundPutProduitTestMoq()
        {
            // Arrange
            var updatedProduit = new Produit
            {
                IdProduit = 1,
                Nom = "ProduitMisAJour",
                Description = "Description mise à jour",
                NomPhoto = "chaise_mise_a_jour.jpg",
                IdMarque = 1,
                IdTypeProduit = 1,
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Produit>((Produit?)null));
            // Act
            var result = _controller.PutProduit(1, updatedProduit).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}