using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TD1.Models;
using TD1.Models.Repository;
using TD1.Models.DTO;
using TD1.Mapper;
using AutoMapper;

namespace TD1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TypeProduitsController(IMapper _mapper, IDataRepository<TypeProduit> _dataRepository) : ControllerBase
    {

        /// <summary>
        /// Recupere un type de produit par son ID et le retourne
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ActionName("GetByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TypeProduitDto>> GetTypeProduit(int id)
        {

            var result = await _dataRepository.GetByIdAsync(id);
            if (result.Value == null)
            {
                return NotFound();
            }
            return _mapper.Map<TypeProduitDto>(result.Value);
        }

        /// <summary>
        /// Recupere tous les types de produits et les retourne
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<TypeProduitDto>>> GetTypeProduits()
        {
            var typeproduit = _mapper.Map<IEnumerable<TypeProduitDto>>((await _dataRepository.GetAllAsync()).Value);
            return new ActionResult<IEnumerable<TypeProduitDto>>(typeproduit);
        }


        /// <summary>
        /// Recupere un types de produits par son nom et le retourne
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        [HttpGet("{str}")]
        [ActionName("GetByString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TypeProduit>> GettypeprosduitByString(string str)
        {
            var typeprosduit = await _dataRepository.GetByStringAsync(str);
            if (typeprosduit.Value == null)
            {
                return NotFound();
            }
            return typeprosduit.Value;
        }


        /// <summary>
        /// Ajoute un type de produit avec un type de produit dans le body et retourne le type de produit ajouté
        /// </summary>
        /// <param name="typeprosduit"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("Post")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TypeProduit>> Posttypeprosduit( [FromBody] TypeProduit typeprosduit)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _dataRepository.AddAsync(typeprosduit);
            return CreatedAtAction("GetByID", new { id = typeprosduit.IdTypeProduit }, typeprosduit);
        }

        /// <summary>
        /// Supprimer un type de produit par son ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ActionName("Delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deletetypeprosduit(int id)
        {
            ActionResult<TypeProduit> typeprosduit = await _dataRepository.GetByIdAsync(id);
            if (typeprosduit.Value == null)
            {
                return NotFound();
            }
            await _dataRepository.DeleteAsync(typeprosduit.Value);
            return NoContent();
        }


        /// <summary>
        /// Modifie un type de produit par son ID et un type de produit depuis le body
        /// </summary>
        /// <param name="id"></param>
        /// <param name="typeprosduit"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ActionName("Update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Puttypeprosduit(int id, [FromBody] TypeProduit typeprosduit)
        {
            if (id != typeprosduit.IdTypeProduit)
            {
                return BadRequest();
            }

            ActionResult<TypeProduit?> typeprosduitToUpdate = await _dataRepository.GetByIdAsync(id);

            if (typeprosduitToUpdate.Value == null)
            {
                return NotFound();
            }

            await _dataRepository.UpdateAsync(typeprosduitToUpdate.Value, typeprosduit);
            return NoContent();
        }
    }
}
