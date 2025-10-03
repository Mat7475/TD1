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

namespace TD1Tests.Controllers.TypeTypeProduitTests
{
    [TestClass]
    [TestCategory("unit")]
    public class TypeTypeProduitsControllerMoqTests 
    {
        private Mock<IDataRepository<TypeProduit>> _mockRepo;
        private TypeProduitsController _controller;
        private TypeProduit _typeProduitCommun;
        private IMapper _mapper;

        [TestInitialize]
        public void Initialize()
        {
            _mockRepo = new Mock<IDataRepository<TypeProduit>>();

            _typeProduitCommun = new TypeProduit
            {
                IdTypeProduit = 1,
                Nom = "TypeProduitDefault"
            };

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappeurProfile>(); 
            });
            _mapper = config.CreateMapper();

            _controller = new TypeProduitsController(
                _mapper,    
                _mockRepo.Object
            );
        }
        [TestMethod]
        public async Task GetTypeProduitTest()
        {

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(_typeProduitCommun);

            ActionResult<TypeProduitDto> result = await _controller.GetTypeProduit(1);

            Assert.IsNotNull(result.Value);
            Assert.IsInstanceOfType(result.Value, typeof(TypeProduitDto));
            Assert.AreEqual(_typeProduitCommun.Nom, result.Value.Nom);
            Assert.AreEqual(_typeProduitCommun.IdTypeProduit, result.Value.IdTypeProduit);
        }

        [TestMethod()]
        public void NotFoundGetTypeProduitTestMoq()
        {

            _mockRepo.Setup(repo => repo.GetByIdAsync(0))
                     .ReturnsAsync(new ActionResult<TypeProduit>((TypeProduit?)null));

            ActionResult<TypeProduitDto> result = _controller.GetTypeProduit(0).GetAwaiter().GetResult();

            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task GetAllTypeProduitsTest_AutoMapper()
        {
            // Given
            var TypeProduitsList = new List<TypeProduit>
            {
                _typeProduitCommun,
                new TypeProduit
                {
                    IdTypeProduit = 2,
                    Nom = "TypeProduitSecondaire"
                }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync())
                     .ReturnsAsync(TypeProduitsList);

            // When
            ActionResult<IEnumerable<TypeProduitDto>> result = await _controller.GetTypeProduits();

            // Then
            Assert.IsNotNull(result.Value);
            var resultList = result.Value.ToList();
            Assert.AreEqual(2, resultList.Count);
            Assert.AreEqual("TypeProduitDefault", resultList[0].Nom);
            Assert.AreEqual("TypeProduitSecondaire", resultList[1].Nom);
        }


        [TestMethod()]
        public void GetTypeProduitByStringTestMoq()
        {
            // Given
            _mockRepo.Setup(repo => repo.GetByStringAsync("TypeProduitDefault"))
                     .ReturnsAsync(new ActionResult<TypeProduit>(_typeProduitCommun));
            // When
            ActionResult<TypeProduit> result = _controller.GettypeprosduitByString("TypeProduitDefault").GetAwaiter().GetResult();
            // Then
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Value, typeof(TypeProduit));
            Assert.AreEqual(_typeProduitCommun.Nom, result.Value.Nom);
        }

        [TestMethod()]
        public void NotFoundGetTypeProduitByStringTestMoq()
        {
            // Given
            _mockRepo.Setup(repo => repo.GetByStringAsync("NonExistentProduct"))
                     .ReturnsAsync(new ActionResult<TypeProduit>((TypeProduit?)null));
            // When
            ActionResult<TypeProduit> result = _controller.GettypeprosduitByString("NonExistentProduct").GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void PostTypeProduitTestMoq()
        {
            // Given
            var newTypeProduit = new TypeProduit
            {
                IdTypeProduit = 3,
                Nom = "NouveauTypeProduit"
            };
            _mockRepo.Setup(repo => repo.AddAsync(newTypeProduit))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // When
            var result = _controller.Posttypeprosduit(newTypeProduit).GetAwaiter().GetResult();
            // Then
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdAtActionResult);
            Assert.AreEqual("GetByID", createdAtActionResult.ActionName);
            Assert.AreEqual(newTypeProduit.IdTypeProduit, ((TypeProduit)createdAtActionResult.Value).IdTypeProduit);
            _mockRepo.Verify(repo => repo.AddAsync(newTypeProduit), Times.Once);
        }

        [TestMethod()]
        public void PutTypeProduitTestMoq()
        {
            // Given
            var existingTypeProduit = new TypeProduit
            {
                IdTypeProduit = 1,
                Nom = "TypeProduitDefault"
            };
            var updatedTypeProduit = new TypeProduit
            {
                IdTypeProduit = 1,
                Nom = "TypeProduitMisAJour"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<TypeProduit>(existingTypeProduit));
            _mockRepo.Setup(repo => repo.UpdateAsync(existingTypeProduit, updatedTypeProduit))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // When
            var result = _controller.Puttypeprosduit(1, updatedTypeProduit).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.UpdateAsync(existingTypeProduit, updatedTypeProduit), Times.Once);
        }

        [TestMethod()]
        public void DeleteTypeProduitTestMoq()
        {
            // Given
            var TypeProduitToDelete = new TypeProduit
            {
                IdTypeProduit = 1,
                Nom = "TypeProduitDefault"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<TypeProduit>(TypeProduitToDelete));
            _mockRepo.Setup(repo => repo.DeleteAsync(TypeProduitToDelete))
                     .Returns(Task.CompletedTask)
                     .Verifiable();
            // When
            var result = _controller.Deletetypeprosduit(1).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result, typeof(NoContentResult));
            _mockRepo.Verify(repo => repo.DeleteAsync(TypeProduitToDelete), Times.Once);
        }

        [TestMethod()]
        public void NotFoundDeleteTypeProduitTestMoq()
        {
            // Given
            _mockRepo.Setup(repo => repo.GetByIdAsync(999))
                     .ReturnsAsync(new ActionResult<TypeProduit>((TypeProduit?)null));
            // When
            var result = _controller.Deletetypeprosduit(999).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod()]
        public void BadRequestPutTypeProduitTestMoq()
        {
            // Given
            var updatedTypeProduit = new TypeProduit
            {
                IdTypeProduit = 2, 
                Nom = "TypeProduitMisAJour"
            };
            // When
            var result = _controller.Puttypeprosduit(1, updatedTypeProduit).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod()]
        public void BadRequestPostTypeProduitTestMoq()
        {
            // Given
            var newTypeProduit = new TypeProduit
            {
                IdTypeProduit = 3,
                Nom = "NouveauTypeProduit"
            };
            _controller.ModelState.AddModelError("Nom", "Le nom est requis");
            // When
            var result = _controller.Posttypeprosduit(newTypeProduit).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [TestMethod()]
        public void NotFoundPutTypeProduitTestMoq()
        {
            // Given
            var updatedTypeProduit = new TypeProduit
            {
                IdTypeProduit = 1,
                Nom = "TypeProduitMisAJour"
            };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(new ActionResult<TypeProduit>((TypeProduit?)null));
            // When
            var result = _controller.Puttypeprosduit(1, updatedTypeProduit).GetAwaiter().GetResult();
            // Then
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}