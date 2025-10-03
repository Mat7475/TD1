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

namespace TD1Tests.Controllers.MarqueTests
{
    [TestClass]
    [TestCategory("unit")]
    public class MarquesControllerMoqTests
    {
        private Mock<IDataRepository<Marque>> _mockRepo;
        private MarquesController _controller;
        private Marque _MarqueCommun;
        private IMapper _mapper;

        [TestInitialize]
        public void Initialize()
        {
            // Création du mock du repository
            _mockRepo = new Mock<IDataRepository<Marque>>();

            // Création du Marque de référence
            _MarqueCommun = new Marque
            {
                IdMarque = 1,
                Nom = "MarqueDefault",
            };

            // Configuration AutoMapper avec ton profil existant
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>(); 
            });
            _mapper = config.CreateMapper();

            // Injection dans le controller
            _controller = new MarquesController(
                _mapper,    // AutoMapper réel
                _mockRepo.Object
            );
        }
        [TestMethod]
        public async Task GetMarqueTest()
        {

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(_MarqueCommun);

            ActionResult<MarqueDto> result = await _controller.Getmarque(1);

            Assert.IsNotNull(result.Value);
            Assert.IsInstanceOfType(result.Value, typeof(MarqueDto));
            Assert.AreEqual(_MarqueCommun.Nom, result.Value.Nom);
            Assert.AreEqual(_MarqueCommun.IdMarque, result.Value.IdMarque);
        }

        [TestMethod()]
        public void NotFoundGetMarqueTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIdAsync(0))
                     .ReturnsAsync(new ActionResult<Marque>((Marque?)null));
            // Act
            ActionResult<MarqueDto> result = _controller.Getmarque(0).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task GetAllMarquesTest_AutoMapper()
        {
            // Arrange
            var MarquesList = new List<Marque>
            {
                _MarqueCommun,
                new Marque
                {
                    IdMarque = 2,
                    Nom = "MarqueSecondaire",
                }
            };

            // Mock du repository → retourne la liste de Marques
            _mockRepo.Setup(repo => repo.GetAllAsync())
                     .ReturnsAsync(MarquesList);

            // Act
            ActionResult<IEnumerable<MarqueDto>> result = await _controller.Getmarques();

            // Assert
            Assert.IsNotNull(result.Value);
            var resultList = result.Value.ToList();
            Assert.AreEqual(2, resultList.Count);
            Assert.AreEqual("MarqueDefault", resultList[0].Nom);
            Assert.AreEqual("MarqueSecondaire", resultList[1].Nom);
        }


        [TestMethod()]
        public void GetMarqueByStringTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByStringAsync("MarqueDefault"))
                     .ReturnsAsync(new ActionResult<Marque>(_MarqueCommun));
            // Act
            ActionResult<Marque> result = _controller.GetmarqueByString("MarqueDefault").GetAwaiter().GetResult();
            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Value, typeof(Marque));
            Assert.AreEqual(_MarqueCommun.Nom, result.Value.Nom);
        }

        [TestMethod()]
        public void NotFoundGetMarqueByStringTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByStringAsync("NonExistentProduct"))
                     .ReturnsAsync(new ActionResult<Marque>((Marque?)null));
            // Act
            ActionResult<Marque> result = _controller.GetmarqueByString("NonExistentProduct").GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void PostMarqueTestMoq()
        {
            // Arrange
            var newMarque = new Marque
            {
                IdMarque = 3,
                Nom = "NouveauMarque",
            };
            _mockRepo.Setup(repo => repo.AddAsync(newMarque))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // Act
            var result = _controller.Postmarque(newMarque).GetAwaiter().GetResult();
            // Assert
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdAtActionResult);
            Assert.AreEqual("GetByID", createdAtActionResult.ActionName);
            Assert.AreEqual(newMarque.IdMarque, ((Marque)createdAtActionResult.Value).IdMarque);
            _mockRepo.Verify(repo => repo.AddAsync(newMarque), Times.Once);
        }

        [TestMethod()]
        public void PutMarqueTestMoq()
        {
            // Arrange
            var existingMarque = new Marque
            {
                IdMarque = 1,
                Nom = "MarqueDefault"
            };
            var updatedMarque = new Marque
            {
                IdMarque = 1,
                Nom = "MarqueMisAJour"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Marque>(existingMarque));
            _mockRepo.Setup(repo => repo.UpdateAsync(existingMarque, updatedMarque))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // Act
            var result = _controller.Putmarque(1, updatedMarque).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.UpdateAsync(existingMarque, updatedMarque), Times.Once);
        }

        [TestMethod()]
        public void DeleteMarqueTestMoq()
        {
            // Arrange
            var MarqueToDelete = new Marque
            {
                IdMarque = 1,
                Nom = "MarqueDefault"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Marque>(MarqueToDelete));
            _mockRepo.Setup(repo => repo.DeleteAsync(MarqueToDelete))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // Act
            var result = _controller.Deletemarque(1).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.DeleteAsync(MarqueToDelete), Times.Once);
        }

        [TestMethod()]
        public void NotFoundDeleteMarqueTestMoq()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIdAsync(999))
                     .ReturnsAsync(new ActionResult<Marque>((Marque?)null));
            // Act
            var result = _controller.Deletemarque(999).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void BadRequestPutMarqueTestMoq()
        {
            // Arrange
            var updatedMarque = new Marque
            {
                IdMarque = 2, // ID différent de celui passé en paramètre
                Nom = "MarqueMisAJour"
            };
            // Act
            var result = _controller.Putmarque(1, updatedMarque).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod()]
        public void BadRequestPostMarqueTestMoq()
        {
            // Arrange
            var newMarque = new Marque
            {
                IdMarque = 3,
                Nom = "NouveauMarque"
            };
            _controller.ModelState.AddModelError("Nom", "Le nom est requis");
            // Act
            var result = _controller.Postmarque(newMarque).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [TestMethod()]
        public void NotFoundPutMarqueTestMoq()
        {
            // Arrange
            var updatedMarque = new Marque
            {
                IdMarque = 1,
                Nom = "MarqueMisAJour"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<Marque>((Marque?)null));
            // Act
            var result = _controller.Putmarque(1, updatedMarque).GetAwaiter().GetResult();
            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}