using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Users : ControllerBase
    {

        public class NewUser
        {
            public int id { get; set; }
            public string? userName { get; set; }
            public string? firstName { get; set; }
            public string? lastName { get; set; }
            public string? password { get; set; }
        }



        // POST api/<Users>
        string filePath = "C:\\Users\\user1\\Desktop\\WebApiShop\\users.txt";

        [HttpPost]

        public ActionResult<NewUser> post([FromBody] NewUser newUser)
        {

            int numberOfUsers = System.IO.File.ReadLines(filePath).Count();
            newUser.id = numberOfUsers + 1;
            string userJson = JsonSerializer.Serialize(newUser);
            System.IO.File.AppendAllText(filePath, userJson + Environment.NewLine);
            return CreatedAtAction(nameof(Get), new { id = newUser.id }, newUser);

        }

        public class User
        {
            public string userName { get; set; }
            public string? password { get; set; }

        }
        [HttpPost("login")]
        public ActionResult<NewUser> post([FromBody] User User)
        {

            using (StreamReader reader = System.IO.File.OpenText(filePath))
            {
                string? currentLine;
                while ((currentLine = reader.ReadLine()) != null)
                {
                    NewUser user = JsonSerializer.Deserialize<NewUser>(currentLine);
                    if (User != null && User.userName == user.userName && User.password == user.password)
                        return Ok(user);
                }

                return NotFound();


            }

        }







        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }



        // GET api/<Users>/5
        [HttpGet("{id}")]
        public ActionResult<NewUser> Get(int id)
        {
            using (StreamReader reader = System.IO.File.OpenText(filePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    NewUser user = JsonSerializer.Deserialize<NewUser>(currentUserInFile);
                    if (user.id == id)
                        return Ok(user);
                }
            }
            return NotFound();

        }




        // PUT api/<Users>/5
        [HttpPut("{id}")]

        public ActionResult<NewUser> Put(int id, [FromBody] NewUser userToUpdate)
        {
            string textToReplace = string.Empty;
            using (StreamReader reader = System.IO.File.OpenText(filePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    NewUser user = JsonSerializer.Deserialize<NewUser>(currentUserInFile);
                    if (user.id == id)
                    {
                        textToReplace = currentUserInFile;
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(textToReplace))
            {
                string text = System.IO.File.ReadAllText(filePath);
                string updatedUserJson = JsonSerializer.Serialize(userToUpdate);
                text = text.Replace(textToReplace, updatedUserJson);

                System.IO.File.WriteAllText(filePath, text);
                return Ok(userToUpdate);
            }
            else
            {
                return NotFound();
            }
        }


        // DELETE api/<Users>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }

}
