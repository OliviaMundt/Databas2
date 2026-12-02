using Labb2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.Hosting;
using Labb2;
using Labb2.DAL;

namespace Labb2.Controllers
{
    public class DishController : Controller
    {
        private DishRepository _dishRepo = new DishRepository();
        private DietRepository _dietRepo = new DietRepository();

        public IActionResult Index(string? search, string? sortOrder, int? dietId)
        {
            ViewData["CurrentSearch"] = search;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["CurrentDiet"] = dietId;
            ViewBag.AllDiets = _dietRepo.GetAllDiets();

            if (search != null)
            {
                return View(_dishRepo.SearchDishes(search));
            }

            if (sortOrder == "time")
            {
                return View(_dishRepo.SortDishByTime());
            }

            if (dietId.HasValue)
            {
                return View(_dishRepo.FilterDishesByDiet(dietId.Value));
            }

            return View(_dishRepo.GetAllDishes());

        }

        [HttpGet]
        public IActionResult Create()
        {
            CreateDishViewModel vm = new CreateDishViewModel
            {
                AllDiets = _dietRepo.GetAllDiets(),
                ChosenDiets = new List<int>()
            };

            return View(vm);

        }

        [HttpPost]
        public IActionResult Create(CreateDishViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AllDiets = _dietRepo.GetAllDiets();
                return View(vm);
            }

            var allDiets = _dietRepo.GetAllDiets();
            var selectedDiets = allDiets.Where(d => vm.ChosenDiets.Contains(d.DietId)).ToList();

            Dish newDish = new Dish
            {
                Name = vm.Name,
                Time = vm.Time,
                Diets = selectedDiets
            };

            _dishRepo.AddDish(newDish);

            return RedirectToAction("Index");
        }



        public IActionResult Plan()
        {
            ViewData["Rubrik"] = "Planera din matlagning";
            return View(_dishRepo.GetAllDishes());
        }

        [HttpPost]
        public IActionResult Plan(List<int> DishList)
        {
            ViewData["Rubrik"] = "Planera din matlagning";

            int sum = 0;
            var dishes = _dishRepo.GetAllDishes();
            var selectedDishes = dishes.Where(d => DishList.Contains(d.DishId)).ToList();

            foreach (var dish in selectedDishes)
            {
                sum = sum + dish.Time;
            }

            ViewData["Den sammanlagda tiden"] = sum;
            ViewBag.AntalValda = selectedDishes.Count;
            return View(dishes);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Dish? dish = _dishRepo.GetDishById(id);
            if (dish == null)
            {
                return NotFound();
            }

            CreateDishViewModel vm = new CreateDishViewModel
            {
                DishId = dish.DishId,
                Name = dish.Name,
                Time = dish.Time,
                AllDiets = _dietRepo.GetAllDiets(),
                ChosenDiets = dish.Diets.Select(d => d.DietId).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(CreateDishViewModel vm, string action)
        {
            if (action == "delete")
            {
                Dish? dish = _dishRepo.GetDishById(vm.DishId);
                if (dish == null)
                {
                    return NotFound();
                }

                _dishRepo.DeleteDish(dish);
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                vm.AllDiets = _dietRepo.GetAllDiets();
                if (vm.ChosenDiets == null)
                {
                    vm.ChosenDiets = new List<int>();
                }
                return View(vm);
            }

            List<Diet> selectedDiets = new List<Diet>();
            if (vm.ChosenDiets != null)
            {
                foreach (int dietId in vm.ChosenDiets)
                {
                    selectedDiets.Add(new Diet { DietId = dietId });
                }
            }

            Dish dishUpdate = new Dish
            {
                DishId = vm.DishId,
                Name = vm.Name,
                Time = vm.Time,
                Diets = selectedDiets
            };

            _dishRepo.UpdateDish(dishUpdate);
            return RedirectToAction("Index");
        }

    }

}

