using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using TD1.Mapper;
using TD1.Models;
using TD1.Models.DataManager;
using TD1.Models.DTO;
using TD1.Models.Repository;

namespace TD1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProduitsController(IMapper _mapper, IProduitRepository _dataRepository) : ControllerBase
    {

        /// <summary>
        /// Recupere un produit par son ID et le retourne
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ActionName("GetByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProduitDetailDto>> GetProduit(int id)
        {

            var result = await _dataRepository.GetByIdAsync(id);
            if (result.Value == null)
            {
                return NotFound();
            }
            return _mapper.Map<ProduitDetailDto>(result.Value);
        }

        /// <summary>
        /// Recupere tous les produits et les retourne
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ProduitDto>>> GetProduits()
        {
            var produits = _mapper.Map<IEnumerable<ProduitDto>>((await _dataRepository.GetAllAsync()).Value);
            return new ActionResult<IEnumerable<ProduitDto>>(produits);
        }


        /// <summary>
        /// Recupere un produit par son nom et le retourne
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        [HttpGet("{str}")]
        [ActionName("GetByString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Produit>> GetProduitByString(string str)
        {
            var produit = await _dataRepository.GetByStringAsync(str);
            if (produit.Value == null)
            {
                return NotFound();
            }
            return produit.Value;
        }


        /// <summary>
        /// Ajoute un produit avec un produit dans le body et retourne le produit ajouté
        /// </summary>
        /// <param name="produit"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("Post")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Produit>> PostProduit([FromBody] ProduitPostDTO produit)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newProduit = _mapper.Map<Produit>(produit);
            await _dataRepository.AddAsync(newProduit);

            return CreatedAtAction("GetByID", new { id = newProduit.IdProduit }, newProduit);
        }   

        /// <summary>
        /// Supprimer un produit par son ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ActionName("Delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteProduit(int id)
        {
            ActionResult<Produit> produit = await _dataRepository.GetByIdAsync(id);
            if (produit.Value == null)
            {
                return NotFound();
            }
            await _dataRepository.DeleteAsync(produit.Value);
            return NoContent();
        }


        /// <summary>
        /// Modifie un produit par son ID et un produit depuis le body
        /// </summary>
        /// <param name="id"></param>
        /// <param name="produit"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ActionName("Update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutProduit(int id, [FromBody] Produit produit)
        {
            if (id != produit.IdProduit)
            {
                return BadRequest();
            }

            ActionResult<Produit?> prodToUpdate = await _dataRepository.GetByIdAsync(id);

            if (prodToUpdate.Value == null)
            {
                return NotFound();
            }

            await _dataRepository.UpdateAsync(prodToUpdate.Value, produit);
            return NoContent();
        }


        /// <summary>
        /// Récupère les produits filtrés par nom, type ou marque.
        /// </summary>
        /// <param name="filters">Contient les id et le nom</param>
        /// <returns>Liste des produits correspondant aux filtres appliqués.</returns>
        [HttpGet("filter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ProduitDto>>> GetProduitFilters(
            [FromQuery] string? str,
            [FromQuery] int idType = 0,
            [FromQuery] int idMarque = 0)
        {
            var produits = await _dataRepository.GetByFilters(str, idType, idMarque);

            if (produits == null || !produits.Value.Any())
            {
                return NoContent();
            }

            var produitDtos = _mapper.Map<IEnumerable<ProduitDto>>(produits.Value);
            return Ok(produitDtos);
        }

    }
}
