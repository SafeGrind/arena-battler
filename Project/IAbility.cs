using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public interface IAbility
    {
        string Name { get; }
        string Description { get; }
        int StaminaCost { get; }
        void Use(Classes.Character user, Classes.Character target);
    }
}
