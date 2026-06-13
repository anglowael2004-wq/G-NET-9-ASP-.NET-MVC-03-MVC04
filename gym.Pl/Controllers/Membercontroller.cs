using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gym.Pl.Controllers
{
    [Authorize]
    public class Membercontroller : Controller
    {
        private readonly Imemerserver _memberServer;
        private readonly Iattchmentserver iattchmentserver;

        public Membercontroller(Imemerserver memberServer, Iattchmentserver iattchmentserver)
        {
            _memberServer = memberServer;
            this.iattchmentserver = iattchmentserver;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberServer.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
            var result = await _memberServer.CreateMemberAsync(model, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Member successfully created.";
            else
                TempData["ErrorMessage"] = "Failed to create member. Please try again.";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberServer.getmemberdetailsbyidaync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        public async Task<IActionResult> HealthRecord(int id, CancellationToken ct)
        {
            var healthRecord = await _memberServer.GetHealthRecordAsync(id, ct);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "Health record not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(healthRecord);

        }
        [HttpGet]
        public async Task<IActionResult> Editmember(int id, CancellationToken ct)
        {
            var memberupdate = await _memberServer.GetMemberToUpdateAsync(id, ct);
            if(memberupdate == null)
            {
                TempData["ErrorMessage"] = "MEMBER IS not found.";

                return RedirectToAction(nameof(Index));
            }
            return View(memberupdate);

        }
        [HttpPost]
        public async Task<IActionResult> Editmember(int id,MemberToUpdateViewModel model,CancellationToken ct )
        {
            if(!ModelState.IsValid)return View(model);
            var result= await _memberServer.updatememberdetailsaynce(id, model, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "MEMBER UPDATE SUCCESS.";
            else
                TempData["ErrorMessage"] = "   FAILD TO UPDATE MEMBER";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member=await _memberServer.getmemberdetailsbyidaync(id,ct);
           if (member==null)
                {
                TempData["ErrorMessage"] = "MEMBER IS not found.";
                return RedirectToAction(nameof(Index));

            }
           return View();
        }
        [HttpPost]
        public async Task<IActionResult> Deleteconfirmed([FromRoute]int id, CancellationToken ct)
        {
            var result=await _memberServer.deletemember(id,ct);
            if(result.Success)
                TempData["SuccessMessage"] = "MEMBER DELETE SUCCESS.";
            else
                TempData["ErrorMessage"] = "   FAILD TO DELETE MEMBER";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> picture(int id, CancellationToken ct)
        {
            var member = await _memberServer.getmemberdetailsbyidaync(id);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo)) return NotFound("");
            var result =  iattchmentserver.getfile(member.Phone, "Memberphoto");
            if (result is null) return NotFound("");
            return File(result.Value.stream,result.Value.contenttype);


        }
    }
}
