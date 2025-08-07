using Microsoft.AspNetCore.Mvc;
using TransferManagement.Models;

namespace TransferManagement.Controllers
{
    public class TransferController : Controller
    {
        public IActionResult InitiateFitment()
        {
            var model = new TransferManagementViewModel
            {
                CurrentStep = 4, // Start at Documents & Remarks step as shown in image
                IsEmployeeDetailsComplete = true,
                IsTravelDetailsComplete = true,
                IsSkillRoleComplete = true
            };
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> InitiateFitment(TransferManagementViewModel model, string action)
        {
            switch (action?.ToLower())
            {
                case "back":
                    return RedirectToAction("SkillRole", new { step = 3 });
                    
                case "draft":
                    // Save as draft logic
                    TempData["Message"] = "Transfer request saved as draft successfully.";
                    return View(model);
                    
                case "next":
                    if (ModelState.IsValid)
                    {
                        // Process the form submission
                        await ProcessTransferRequest(model);
                        return RedirectToAction("Preview");
                    }
                    break;
            }

            return View(model);
        }

        public IActionResult EmployeeDetails(int step = 1)
        {
            var model = new TransferManagementViewModel
            {
                CurrentStep = step,
                IsEmployeeDetailsComplete = step > 1
            };
            return View("InitiateFitment", model);
        }

        public IActionResult TravelDetails(int step = 2)
        {
            var model = new TransferManagementViewModel
            {
                CurrentStep = step,
                IsEmployeeDetailsComplete = true,
                IsTravelDetailsComplete = step > 2
            };
            return View("InitiateFitment", model);
        }

        public IActionResult SkillRole(int step = 3)
        {
            var model = new TransferManagementViewModel
            {
                CurrentStep = step,
                IsEmployeeDetailsComplete = true,
                IsTravelDetailsComplete = true,
                IsSkillRoleComplete = step > 3
            };
            return View("InitiateFitment", model);
        }

        public IActionResult Preview()
        {
            var model = new TransferManagementViewModel
            {
                CurrentStep = 5,
                IsEmployeeDetailsComplete = true,
                IsTravelDetailsComplete = true,
                IsSkillRoleComplete = true
            };
            return View(model);
        }

        private async Task ProcessTransferRequest(TransferManagementViewModel model)
        {
            // Handle file uploads
            if (model.Form1196 != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                
                var fileName = Path.GetFileName(model.Form1196.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Form1196.CopyToAsync(stream);
                }
            }

            if (model.Resume != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                
                var fileName = Path.GetFileName(model.Resume.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Resume.CopyToAsync(stream);
                }
            }

            // Here you would typically save to database
            // For now, we'll just simulate processing
            await Task.Delay(100);
        }
    }
}