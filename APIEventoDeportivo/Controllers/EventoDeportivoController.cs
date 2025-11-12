using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace APIEventoDeportivo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoDeportivoController : ControllerBase
    {
        private static List<Models.EventoDeportivoModel> listaEventos = new List<Models.EventoDeportivoModel>()
        {
            new Models.EventoDeportivoModel(){ Id = 1, NombreEvento = "Maratón Ciudad", Tipo = "Atletismo", Fecha = new DateTime(2025, 5, 10), Lugar = "Parque Central", Participantes = 10, CostoInscripción = 50 },
            new Models.EventoDeportivoModel(){ Id = 2, NombreEvento = "Torneo de Fútbol", Tipo = "Fútbol", Fecha = new DateTime(2025, 6, 20), Lugar = "Estadio Municipal", Participantes = 16, CostoInscripción = 200 },
            new Models.EventoDeportivoModel(){ Id = 3, NombreEvento = "Competencia de Natación", Tipo = "Natación", Fecha = new DateTime(2025, 7, 15), Lugar = "Piscina Olímpica", Participantes = 13, CostoInscripción = 30 }
        };

        // GET: api/eventodeportivo
        [HttpGet]
        public IActionResult GetEventos()
        {
            return Ok(listaEventos);
        }

        // GET: api/eventodeportivo/1
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetEvento(int id)
        {
            var evento = listaEventos.FirstOrDefault(e => e.Id == id);
            if (evento == null)
            {
                return NotFound();
            }
            return Ok(evento);
        }

        // POST: api/eventodeportivo
        [HttpPost]
        public IActionResult AddEvento([FromBody] Models.EventoDeportivoModel nuevoEvento)
        {
            listaEventos.Add(nuevoEvento);
            return CreatedAtAction(nameof(GetEvento), new { id = nuevoEvento.Id }, nuevoEvento);
        }

        // PUT: api/eventodeportivo/1
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateEvento(int id, [FromBody] Models.EventoDeportivoModel eventoActualizado)
        {
            var evento = listaEventos.FirstOrDefault(e => e.Id == id);
            if (evento == null)
            {
                return NotFound();
            }

            evento.NombreEvento = eventoActualizado.NombreEvento;
            evento.Tipo = eventoActualizado.Tipo;
            evento.Fecha = eventoActualizado.Fecha;
            evento.Lugar = eventoActualizado.Lugar;
            evento.Participantes = eventoActualizado.Participantes;
            evento.CostoInscripción = eventoActualizado.CostoInscripción;

            return NoContent();
        }

        // DELETE: api/eventodeportivo/1
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteEvento(int id)
        {
            var evento = listaEventos.FirstOrDefault(e => e.Id == id);
            if (evento == null)
            {
                return NotFound();
            }

            listaEventos.Remove(evento);
            return NoContent();
        }
    }
}
