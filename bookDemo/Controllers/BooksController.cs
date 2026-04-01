using bookDemo.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using bookDemo.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace bookDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            
            var books = ApplicationContext.Books;
            return Ok(books);
        }

        [HttpGet("{id:int}")] 
        // eğer ki aynı url, aynı endpoint'de 2 aynı metod olursa
        // error verir bunların endpoint'i ya da metodları farklı olmalı!
        public IActionResult GetOneBook([FromRoute(Name = "id")]int id) // [FromRoute(Name = "id") yapısı ile id'nin nereden
            // geldiğini belirtiriz ki url'de parametreler karışmasın, bug olmasın.
        {

            var book = ApplicationContext.Books.Where(b=>b.Id.Equals(id)).SingleOrDefault();
            if(book is null) { return NotFound(); } //404 erroru veriyoruz 
            //SingleOrDefault ile -> ya 1 tane ya da null döndür diyoruz.
            return Ok(book);
        }

        [HttpPost]
        public IActionResult CreateOneBook([FromBody]Book book)
        {
            try
            {
                if (book is null)
                    return BadRequest(); // 400 , yanlış veri
                ApplicationContext.Books.Add(book);
                return StatusCode(201, book);
            }
            catch (Exception ex)
            {

               return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateOneBook([FromRoute(Name ="id")] int id, [FromBody] Book book)
        {
            var entity = ApplicationContext.Books.Find(b => b.Id.Equals(id));
            if (entity is null) return NotFound(); // 404 kodu ile dönüş
            if (id != book.Id) return BadRequest(); //400 kodu ile dönüş
            ApplicationContext.Books.Remove(entity);
            book.Id = entity.Id;
            ApplicationContext.Books.Add(book);
            return Ok(book);

        }
        [HttpDelete]
        public IActionResult DeleteAllBook()
        {
            
            ApplicationContext.Books.Clear();
            return NoContent(); //204 code 
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteOneBook([FromRoute(Name ="id")] int id)
        {
            var entity = ApplicationContext.Books.Find(b => b.Id.Equals(id));
            if (entity is null) return NotFound(new
            {
                StatusCode=404,
                message =$"Book with id:{id} could not found."
            }); // 404 
            ApplicationContext.Books.Remove(entity);
            return NoContent();
        }
        [HttpPatch("{id:int}")]
        public IActionResult PartiallyUpdateOneBook([FromRoute(Name ="id")]int id,[FromBody] JsonPatchDocument<Book> bookPatch)
        {
            // check entity
            var entity = ApplicationContext.Books.Find(b => b.Id.Equals(id));
            if (entity is null) return NotFound(); // 404
            bookPatch.ApplyTo(entity);
            return NoContent(); //204

        }
    }
}
