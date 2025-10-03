using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TD1.Mapper;
using TD1.Models;
using TD1.Models.DTO;
using TD1.Models.Repository;

namespace TD1.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MarquesController(IMapper _mapper, IDataRepository<Marque> _dataRepository) : ControllerBase
    {

        /// <summary>
        /// Recupere une marque par son ID et le retourne
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ActionName("GetByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MarqueDto>> Getmarque(int id)
        {

            var result = await _dataRepository.GetByIdAsync(id);
            if (result.Value == null)
            {
                return NotFound();
            }
            return _mapper.Map<MarqueDto>(result.Value);
        }

        /// <summary>
        /// Recupere toutes les marques et les retourne
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MarqueDto>>> Getmarques()
        {
            var marques = _mapper.Map<IEnumerable<MarqueDto>>((await _dataRepository.GetAllAsync()).Value);
            return new ActionResult<IEnumerable<MarqueDto>>(marques);
        }


        /// <summary>
        /// Recupere une marque par son nom et le retourne
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        [HttpGet("{str}")]
        [ActionName("GetByString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Marque>> GetmarqueByString(string str)
        {
            var marque = await _dataRepository.GetByStringAsync(str);
            if (marque.Value == null)
            {
                return NotFound();
            }
            return marque.Value;
        }


        /// <summary>
        /// Ajoute une marque avec une marque dans le body et retourne la marque ajouté
        /// </summary>
        /// <param name="marque"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("Post")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Marque>> Postmarque( [FromBody] Marque marque)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _dataRepository.AddAsync(marque);
            return CreatedAtAction("GetByID", new { id = marque.IdMarque }, marque);
        }

        /// <summary>
        /// Supprimer une marque par son ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ActionName("Delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deletemarque(int id)
        {
            ActionResult<Marque> marque = await _dataRepository.GetByIdAsync(id);
            if (marque.Value == null)
            {
                return NotFound();
            }
            await _dataRepository.DeleteAsync(marque.Value);
            return NoContent();
        }


        /// <summary>
        /// Modifie une marque par son ID et une marque depuis le body
        /// </summary>
        /// <param name="id"></param>
        /// <param name="marque"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ActionName("Update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Putmarque(int id, [FromBody] Marque marque)
        {
            if (id != marque.IdMarque)
            {
                return BadRequest();
            }

            ActionResult<Marque?> marqueToUpdate = await _dataRepository.GetByIdAsync(id);

            if (marqueToUpdate.Value == null)
            {
                return NotFound();
            }

            await _dataRepository.UpdateAsync(marqueToUpdate.Value, marque);
            return NoContent();
        }
    }
}
