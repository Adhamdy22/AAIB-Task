using Data;
using Microsoft.Extensions.Logging;
using Models;
using Repos.repos.Interfaces;
using Repositeries.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repos.repos.Classes
{
    public class AuthRepo(AppDbContext context) : MainRepo<User>(context), IAuthRepo
    {
    }
}
