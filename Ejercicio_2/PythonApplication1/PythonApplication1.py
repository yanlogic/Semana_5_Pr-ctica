import math
nota = int(input("Buen día. Ingrese una nota: "))

if nota >= 0 and nota <= 20:
    print("==================")
    match nota:
        case _ if 0 <= nota <= 10:
            print("Rendimiento: Desaprobado.")
        case _ if 11 <= nota <= 13:
            print("Rendimiento: Regular.")
        case _ if 14 <= nota <= 17:
            print("Rendimiento: Bueno.")
        case _:
            print("Rendimiento: Excelente.")

    if nota >= 14 and nota % 2 == 0:
        print("Buen rendimiento con nota par.")
    else:
        if nota >= 14 and nota % 2 != 0:
            print("Buen rendimiento con nota impar.")
        else:
            if (nota % 2 != 0 or nota < 11) or nota == 12:
                print("Necesita reforzar.")

    print("Raíz cuadrada de la nota: ", round(math.sqrt(nota), 1))
    print("Potencia al cubo de la nota: ", math.pow(nota, 3))
else:
    print("Error. Ingrese una nota válida.")

