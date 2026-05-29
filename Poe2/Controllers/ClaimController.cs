using Microsoft.AspNetCore.Mvc;
using POE2.Models;
using System.Collections.Generic;
using System.Linq;

namespace POE2.Controllers
{
    public class ClaimsController : Controller
    {
        private static List<Claim> claims = new List<Claim>();

        // Dashboard view (loads Shared/Dashboard.cshtml)
        public IActionResult Dashboard()
        {
            return View("~/Views/Shared/Dashboard.cshtml", claims);
        }

        // Search by lecturer name
        [HttpGet]
        public IActionResult Search(string name)
        {
            var results = claims
                .Where(c => !string.IsNullOrEmpty(c.LecturerName) && c.LecturerName.Contains(name))
                .ToList();
            return View("~/Views/Shared/Dashboard.cshtml", results);
        }

        // Filter by status
        [HttpGet]
        public IActionResult Filter(string status)
        {
            var results = claims
                .Where(c => c.Status == status)
                .ToList();
            return View("~/Views/Shared/Dashboard.cshtml", results);
        }

        // Submit new claim
        [HttpPost]
        public IActionResult Submit(Claim claim)
        {
            claim.Id = claims.Count + 1;
            claim.Status = "Pending";
            claims.Add(claim);
            return RedirectToAction("Dashboard");
        }

        // Approve claim
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null) claim.Status = "Approved";
            return RedirectToAction("Dashboard");
        }

        // Reject claim
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null) claim.Status = "Rejected";
            return RedirectToAction("Dashboard");
        }

        // Delete claim
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null) claims.Remove(claim);
            return RedirectToAction("Dashboard");
        }
    }
}


