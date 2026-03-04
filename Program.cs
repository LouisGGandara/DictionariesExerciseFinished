using System.Diagnostics;
using System.Xml.Linq;

int option = 0;
int id;
string brand;
string name;
double price;
string category;
string hasDiscount;
bool discount;
double discountPercent;
Dictionary<int, (string brand, string name, double price, string category, bool discount, double discountPercent)> products = new Dictionary<int, (string, string, double, string, bool, double)>();
do
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Eliminar productor");
    Console.WriteLine("3. Modificar descuento de producto");
    Console.WriteLine("4. Mostrar productos");
    Console.WriteLine("0. Salir");
    option = int.Parse(Console.ReadLine());
    switch (option)
    {
        case 1:
            Console.WriteLine("Ingrese nuevo ID: ");
            id = int.Parse(Console.ReadLine());
            if (products.ContainsKey(id))
            {
                Console.WriteLine("ID ya existe. Intente de nuevo.");
                Console.ReadKey(false);
                break;
            } else
            {
                Console.WriteLine("Ingrese la marca del producto: ");
                brand = Console.ReadLine();
                Console.WriteLine("Ingrese el nombre del producto: ");
                name = Console.ReadLine();
                Console.WriteLine("Ingrese el precio del producto: (Q) ");
                price = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese la categoría del producto: ");
                category = Console.ReadLine();
                do
                {
                    Console.WriteLine("¿Producto tiene descuento? (s / n)");
                    hasDiscount = Console.ReadLine();
                    if (hasDiscount != "s" && hasDiscount != "n")
                    {
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        Console.ReadKey(false);
                    }
                } while (hasDiscount != "s" && hasDiscount != "n");
                if (hasDiscount == "s")
                {
                    discount = true;
                    Console.WriteLine("¿Cual es el porcentaje de descuento?");
                    double percent = double.Parse(Console.ReadLine());
                    percent *= 0.01;
                    discountPercent = 1 - percent;

                } else
                {
                    discount = false;
                    Console.WriteLine("Producto no tiene descuento.");
                    discountPercent = 1;
                }
                products.Add(id, (brand, name, price, category, discount, discountPercent));
                Console.WriteLine("Producto agregado exitósamente.");
                Console.ReadKey(false);
            }
                break;
        case 2:
            Console.WriteLine("Ingrese producto ID a eliminar");
            id = int.Parse(Console.ReadLine());
            if (products.ContainsKey(id))
            {
                products.Remove(id);
                Console.WriteLine("¡Producto eliminado!");
                Console.ReadKey();
            } else
            {
                Console.WriteLine("Producto no existe. Intente de nuevo.");
                Console.ReadKey(false);
            }
                break;
        case 3:
            Console.WriteLine("Ingrese ID de producto del cual modificará su descuento: ");
            id = int.Parse(Console.ReadLine());
            if (products.ContainsKey(id))
            {
                do { 
                hasDiscount = Console.ReadLine();
                if (hasDiscount != "s" && hasDiscount != "n")
                {
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    Console.ReadKey(false);
                }
            } while (hasDiscount != "s" && hasDiscount != "n");
            if (hasDiscount == "s")
            {
                discount = true;
                Console.WriteLine("¿Cual es el porcentaje de descuento?");
                double percent = double.Parse(Console.ReadLine());
                percent *= 0.08;
                discountPercent = 1 - percent;

            }
            else
            {
                discount = false;
                Console.WriteLine("Producto no tiene descuento.");
                discountPercent = 1;
            }
    } else
            {

            }
                break;
        case 4:
            if (products.Count() == 0)
            {
                Console.WriteLine("No hay productos que mostrar.");
                Console.ReadKey(false);
                break;
            }
            foreach (var item in products)
            {
                Console.Write($"Codigo: {item.Key}, ");
                Console.Write($"{item.Value.brand}, ");
                Console.Write($"{item.Value.name}, ");
                Console.Write($"Q{item.Value.price}, ");
                Console.Write($"{item.Value.category}, ");
                if (item.Value.discount)
                {
                    Console.Write($"tiene descuento de: {100-(item.Value.discountPercent*100)}%\n");
                } else
                {
                    Console.Write("no tiene descuento\n");
                }
                Console.WriteLine("------------------------");
            }
            Console.ReadKey(false);
            break;
        default:
            Console.WriteLine("Opción inválida.");
            Console.ReadKey(false);
            break;
    }
} while (option != 0);
Console.WriteLine("Adios!");
Console.ReadKey(false);