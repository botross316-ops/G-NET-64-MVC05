 
using gymmanagement.BLL.Services;
using gymmanagement.BLL.Services.Classes;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Controllers
{
    public class MemberController : Controller
    {
        private readonly MemberServices _memberServices;
        private object memberServices;

        public MemberController(MemberServices memberServices)
        {
            this._memberServices = memberServices;
        }
        [HttpGet]
        public async Task<IActionResult> Index( CancellationToken ct)
        {

            var Member = await _memberServices.GetAllMembersAsync(ct);


        return View(Member);
        
        }
        #region Create member
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateMemberViewModel member, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {  return View(viewName:"Create" ,  member); }

            var result = await _memberServices.CreateMemberAsync(member, ct);

            if(!result)
            {
                ModelState.AddModelError(string.Empty, errorMessage: " Email or phone exist");

                return View(viewName: "Create", member);
                    
                    }
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member= await _memberServices.GetMemberByIdAsync(id, ct);

            if(member is null)
            {

                TempData[key: "ErrorMassege"] = "member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        #endregion
    }
}
