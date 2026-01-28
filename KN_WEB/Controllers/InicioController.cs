using KN_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KN_WEB.Controllers
{
    public class InicioController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginModel modelo)
        {
            ///Enviar modelo.Identificacion y modelo.Contrasenna a la BD para ver si coincide

            return RedirectToAction("ACCION","CONTROLADOR");
        }
    }
}