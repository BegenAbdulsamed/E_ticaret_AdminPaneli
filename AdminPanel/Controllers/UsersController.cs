using System.Threading.Tasks;
using AdminPanel.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;


[AdminSessionAuthorize]
public class UsersController : Controller
{
    private readonly FirestoreUserService _service;
    public UsersController(FirestoreUserService f)
    {
        _service = f;
    }
    public async Task<IActionResult> Index()
    {
        var users = await _service.GetOrdersAsync();
        return View(users);
    }
}