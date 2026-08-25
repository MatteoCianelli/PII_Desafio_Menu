//------------------------------------------------------------------------------
// <copyright file="Table.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private int number;
        public int Number
        {
            get { return number; } set { number = value; }
        }
        public bool IsOccupied { get; private set; }
        private ArrayList order = new ArrayList();

        public Table(int number)
        {
            this.Number = number;
            this.IsOccupied = false;
        }

        public void Occupy()
        {
            this.IsOccupied = true;
        }
        public void Free()
        {
            this.IsOccupied = false;
            this.order.Clear();
        }
        public void AddToOrder(Dish dish)
        {
            this.order.Add(dish);
        }
        public bool HasOrders()
        {
            return this.order.Count > 0;
        }
    }
}