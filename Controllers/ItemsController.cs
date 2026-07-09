using Microsoft.AspNetCore.Mvc;
using Task1WebApi.Models;

namespace Task1WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<Item> Items = new()
    {
        new Item { Id = 1, Name = "iPhone 15", Description = "Смартфон Apple", Price = 35000 },
        new Item { Id = 2, Name = "Ноутбук Dell", Description = "Робочий ноутбук", Price = 45000 },
        new Item { Id = 3, Name = "Гантелі 10кг", Description = "Спортивне обладнання", Price = 1200 }
    };

    private static int _nextId = 4;

    [HttpGet]
    public ActionResult<IEnumerable<Item>> GetAll()
    {
        return Ok(Items);
    }

    [HttpGet("{id}")]
    public ActionResult<Item> GetById(int id)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item == null)
            return NotFound(new { message = $"Елемент з id={id} не знайдено" });

        return Ok(item);
    }

    [HttpPost]
    public ActionResult<Item> Create(Item item)
    {
        item.Id = _nextId++;
        Items.Add(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Item updatedItem)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item == null)
            return NotFound(new { message = $"Елемент з id={id} не знайдено" });

        item.Name = updatedItem.Name;
        item.Description = updatedItem.Description;
        item.Price = updatedItem.Price;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(i => i.Id == id);
        if (item == null)
            return NotFound(new { message = $"Елемент з id={id} не знайдено" });

        Items.Remove(item);
        return NoContent();
    }
}
