using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Cache;
using WebDogApp.Core.Contracts;
using WebDogApp.Infrastructure.Data.Domain;
using WebDogApp.Models.Dog;

namespace WebDogApp.Controllers
{
    public class DogController : Controller
    {
        private readonly IDogService _dogService;
        private readonly IBreedService _breedService;

        public DogController(IDogService dogService, IBreedService breedService)
        {
            this._dogService = dogService;
            this._breedService = breedService;
        }



        // GET: DogController
        public IActionResult Index(string searchStringBreed, string searchStringName, string searchStringAge)
        {
            List<IndexVM> dogs = _dogService.GetDogs(searchStringBreed, searchStringName,searchStringAge)
                .Select(item=>new IndexVM
                {
                    Id = item.Id,
                    Name = item.Name,
                    Age = item.Age,
                    BreedName = item.Breed.Name,
                    Picture = item.picture,

                }).ToList();
            return this.View(dogs);
        }

        // GET: DogController/Details/5
        public IActionResult Details(int id)
        {
            Dog item = _dogService.GetDogById(id);
            if (item==null)
            {
                return NotFound();
            }
            DetailsVM dog = new DetailsVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.picture,
            };
            return View(dog);
        }

        // GET: DogController/Create
        public IActionResult Create()
        {
            var dog = new CreateVM();
            dog.Breeds = _breedService.GetBreeds()
                .Select(c=> new Models.Breed.BreedPairViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                })
                .ToList();
            return View(dog);
        }

        // POST: DogController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm] CreateVM dog)
        {
            if (ModelState.IsValid)
            {
                var createId = _dogService.Create(dog.Name, dog.Age, dog.BreedId, dog.Picture);
                if (createId)

                {
                    return RedirectToAction(nameof(Index));
                }
            }
            
                return View();
            
        }

        // GET: DogController/Edit/5
        public IActionResult Edit(int id)
        {
            Dog item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }
            EditVM dog = new EditVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedId = item.BreedId,
                Picture = item.picture,
            };
            dog.Breeds = _breedService.GetBreeds()
                .Select(c=> new Models.Breed.BreedPairViewModel()
                {
                    Id=c.Id,
                    Name = c.Name
                })
                .ToList();
            return View(dog);
        }

        // POST: DogController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, EditVM bindingModel)
        {
            if(ModelState.IsValid)
            {
                var updated = _dogService.UpdateDog(id,bindingModel.Name, bindingModel.Age,
                    bindingModel.BreedId,bindingModel.Picture);
                if(updated)
                {
                    return this.RedirectToAction("Index");
                }
            }
            return View(bindingModel);
        }

        // GET: DogController/Delete/5
        public IActionResult Delete(int id)
        {
            Dog item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }
            DeleteVM dog = new DeleteVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.picture,
            };
            return View(dog);
        }
      
        // POST: DogController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id,IFormCollection collection)
        {
            var deleted = _dogService.RemoveById(id);

            if(deleted)
                {
                return this.RedirectToAction("Index", "Dog");
            }
            else
            {
                return View();
            }
        }
        
        
    }
}
