using Microsoft.AspNetCore.Mvc;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsernameController : ControllerBase
    {
        // Static list to simulate in-memory database
        private static readonly List<string> _usernames = new() 
        { 

            // changes by Rahul

            "admin", 
            "user1", 
            "guest1" ,
            "guest2" ,
            "guest3" 
        };



        // GET: /Username
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            return Ok(_usernames);
        }

        // GET: /Username/{name}
        [HttpGet("{name}")]
        public ActionResult<string> Get(string name)
        {
            var username = _usernames.FirstOrDefault(u => u.Equals(name, StringComparison.OrdinalIgnoreCase));
            
            if (username == null)
            {
                return NotFound($"Username '{name}' not found.");
            }

            return Ok(username);
        }

        // POST: /Username
        [HttpPost]
        public ActionResult Post([FromBody] string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest("Username cannot be empty.");
            }

            if (_usernames.Contains(username, StringComparer.OrdinalIgnoreCase))
            {
                return Conflict($"Username '{username}' already exists.");
            }

            _usernames.Add(username);
            return CreatedAtAction(nameof(Get), new { name = username }, username);
        }

        // PUT: /Username/{oldName}
        [HttpPut("{oldName}")]
        public ActionResult Put(string oldName, [FromBody] string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                return BadRequest("New username cannot be empty.");
            }

            var index = _usernames.FindIndex(u => u.Equals(oldName, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                return NotFound($"Username '{oldName}' not found.");
            }

            // Check if new name already exists (and it's not the same as the old one, though we're replacing it anyway)
            if (!oldName.Equals(newName, StringComparison.OrdinalIgnoreCase) && 
                _usernames.Contains(newName, StringComparer.OrdinalIgnoreCase))
            {
                return Conflict($"Username '{newName}' already exists.");
            }

            _usernames[index] = newName;
            return NoContent();
        }

        // DELETE: /Username/{name}
        [HttpDelete("{name}")]
        public ActionResult Delete(string name)
        {
            var username = _usernames.FirstOrDefault(u => u.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (username == null)
            {
                return NotFound($"Username '{name}' not found.");
            }

            _usernames.Remove(username);
            return NoContent();
        }
    }
}
