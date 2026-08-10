using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeApp.Shared
{
    public class RecipeRequest
    {
        public string Ingredients { get; set; }
    }

    public class RecipeResponse
    {
        public string RecipeName { get; set; }
        public string RecipeText { get; set; }
        public byte[] ImageData { get; set; }
        public string ErrorMessage { get; set; }
    }
}
