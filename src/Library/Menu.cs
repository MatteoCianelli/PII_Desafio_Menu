//------------------------------------------------------------------------------
// <copyright file="Menu.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa el conjunto de platillos <see cref="Dish"/> disponibles en el
    /// restaurante.
    /// </summary>
    public class Menu
    {
        private ArrayList dishes = new ArrayList();

        public Dish GetDishByName(string dishName)
        {
            foreach(Dish dish in dishes)
            {
                if (dish.Name == dishName)
                {
                    return dish;
                }
            }

            return null;
        }
        public void AddDish(Dish dish)
        {
            this.dishes.Add(dish);
        }
        public void RemoveDish(Dish dish)
        {
            this.dishes.Remove(dish);
        }
    }
}