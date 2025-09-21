import math
descuentoadicional = 0

precio = float(input("Buen día. Ingrese el precio del producto a comprar: S/"))
print("=======================")
print("[1] - Estudiante")
print("[2] - Empleado")
print("[3] - Cliente frecuente")
print("=======================")
codigo = int(input("Seleccione el código de descuento que desea usar: "))

match codigo:
    case 1:
        descuento = 0.10
    case 2:
        descuento = 0.15
    case 3:
        descuento = 0.20
    case n:
        descuento = 0

if descuento == 0:
    print("Por favor, seleccione un valor válido.")
else:
    preciocondescuento = precio - (precio * descuento)
    if precio > 500 and (codigo == 1 or codigo == 2 or codigo == 3):
        descuentoadicional = 0.05
    preciofinal = preciocondescuento - (preciocondescuento * descuentoadicional)
    print("Precio final a pagar: S/", "{:.2f}".format(preciofinal))

