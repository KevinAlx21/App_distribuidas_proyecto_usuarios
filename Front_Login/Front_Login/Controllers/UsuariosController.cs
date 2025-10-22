using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Front_Login.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HttpClient _httpClient;
        private string Url_API = "http://localhost:8080/api/usuario";
        private string Url_Roles_API = "http://localhost:8080/api/roles"; // URL del API de roles

        public UsuariosController()
        {
            _httpClient = new HttpClient();
        }

        // LISTAR USUARIOS
        public async Task<IActionResult> Index()
        {
            var usuarios = await GetUsuariosAsync();
            return View(usuarios);
        }

        private async Task<List<Usuario>> GetUsuariosAsync()
        {
            List<Usuario> usuarios = new List<Usuario>();
            try
            {
                var response = await _httpClient.GetAsync(Url_API);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al listar: {ex.Message}");
            }
            return usuarios;
        }

        // CREAR USUARIO - GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var roles = await GetRolesAsync();
            ViewBag.Roles = roles;
            return View();
        }

        private async Task<List<Roles>> GetRolesAsync()
        {
            List<Roles> roles = new List<Roles>();
            try
            {
                var response = await _httpClient.GetAsync(Url_Roles_API);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    roles = JsonConvert.DeserializeObject<List<Roles>>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener roles: {ex.Message}");
            }
            return roles;
        }

        // CREAR USUARIO - POST
        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                var rol = await GetRolesAsync();
                ViewBag.Roles = rol;
                return View(usuario);
            }

            try
            {
                // Crear un objeto Usuario con fkIdRol como un objeto Roles completo
                var usuarioParaCrear = new Usuario
                {
                    NombreUsuario = usuario.NombreUsuario,
                    ApellidosUsuario = usuario.ApellidosUsuario,
                    EmailUsuario = usuario.EmailUsuario,
                    UserUsuario = usuario.UserUsuario ?? "",
                    PassUsuario = usuario.PassUsuario ?? "",
                    Estado = "A", // Asegúrate de enviar el estado
                    FkIdRol = new Roles { IdRol = usuario.FkIdRol.IdRol } // Usar el IdRol seleccionado
                };

                var json = JsonConvert.SerializeObject(usuarioParaCrear);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(Url_API, content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error API: {errorContent}");
                    ModelState.AddModelError("", "Error al crear el usuario: " + errorContent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ModelState.AddModelError("", "Error de conexión con la API");
            }

            var roles = await GetRolesAsync();
            ViewBag.Roles = roles;
            return View(usuario);
        }

        // EDITAR USUARIO - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuarios = await GetUsuariosAsync();
            var usuario = usuarios.FirstOrDefault(u => u.IdUsuario == id);
            if (usuario == null) return NotFound();
            var roles = await GetRolesAsync();
            ViewBag.Roles = roles;
            return View(usuario);
        }

        // EDITAR USUARIO - POST
        [HttpPost]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            if (usuario == null || usuario.IdUsuario == 0)
                return View(usuario);

            try
            {
                var usuarioParaEditar = new
                {
                    idUsuario = usuario.IdUsuario,
                    nombreUsuario = usuario.NombreUsuario,
                    apellidosUsuario = usuario.ApellidosUsuario,
                    emailUsuario = usuario.EmailUsuario,
                    userUsuario = usuario.UserUsuario ?? "",
                    passUsuario = usuario.PassUsuario ?? "",
                    estadoUsuario = usuario.Estado ?? "A",
                    fkIdRol = new { idRol = usuario.FkIdRol.IdRol }
                };

                var json = JsonConvert.SerializeObject(usuarioParaEditar);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(Url_API, content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error API: {errorContent}");
                    ModelState.AddModelError("", "Error al actualizar el usuario");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ModelState.AddModelError("", "Error de conexión con la API");
            }

            var roles = await GetRolesAsync();
            ViewBag.Roles = roles;
            return View(usuario);
        }

        // ELIMINAR USUARIO - CORREGIDO
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var usuarios = await GetUsuariosAsync();
                var usuario = usuarios.FirstOrDefault(u => u.IdUsuario == id);

                if (usuario != null)
                {
                    var usuarioParaEliminar = new
                    {
                        idUsuario = usuario.IdUsuario,
                        nombreUsuario = usuario.NombreUsuario,
                        apellidosUsuario = usuario.ApellidosUsuario,
                        emailUsuario = usuario.EmailUsuario,
                        userUsuario = usuario.UserUsuario ?? "",
                        passUsuario = usuario.PassUsuario ?? "",
                        estadoUsuario = "I", // Cambiar estado a Inactivo
                        fkIdRol = new { idRol = usuario.FkIdRol.IdRol }
                    };

                    var json = JsonConvert.SerializeObject(usuarioParaEliminar);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.PostAsync(Url_API, content);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new { success = true });
                    }
                }

                return Json(new { success = false, error = "No se pudo eliminar el usuario" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar: {ex.Message}");
                return Json(new { success = false, error = "Error de conexión" });
            }
        }
    }
}