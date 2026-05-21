using System;

namespace maquinaexp
{
    internal class Producto
    {
        private string _nombre;
        private float _precio;
        private int _inventario;

        public string Nombre
        {
            get { return _nombre; }
            private set { _nombre = value; } 
        }

        public float Precio
        {
            get { return _precio; }
            set
            {
                if (value < 0)
                {
                    _precio = 0; 
                }
                else
                {
                    _precio = value;
                }
            }
        }

        public int Inventario
        {
            get { return _inventario; }
            private set { _inventario = value; } 
        }
        public Producto(string nombre, float precio, int inventario)
        {
            this.Nombre = nombre;
            this.Precio = precio;
            this.Inventario = inventario;
        }

        public string Comprar(int cantidad)
        {
            if (_inventario == 0)
            {
                return "si producto esta agotado" + _nombre ;
            }
            if (_inventario < cantidad)
            {
                return "no hay cantidad suficiente" + _nombre;
            }

            _inventario = _inventario - cantidad;

            return " quedan " + _inventario + " piezas de " + _nombre + ".";
        }
        public string Abastecer(int cantidad)
        {
            if (cantidad <= 0)
            {
                return "Error: La cantidad a surtir debe ser mayor a cero.";
            }

            _inventario = _inventario + cantidad;
            return "Se agregaron " + cantidad + " piezas de " + _nombre + ". Nuevo inventario: " + _inventario;
        }
    }
}