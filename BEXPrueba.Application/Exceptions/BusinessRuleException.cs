using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Exceptions
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
