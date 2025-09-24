def t1_ejer():

  print("1. MEDICINA\n2. INGENIERIA\n3. NEGOCIOS\n4. EDUCACION")

  facultad=input("Ingrese su facultad: ").upper()

  carrera=input("Carrera a la que pertenece: ")



  creditos=int(input("Ingrese su cantidad de creditos: "))

  nt_prom=float(input("Ingrese su promedio de notas: "))

  colegio=input("Ingrese su colegio (publico/privado): ").lower()

   

  match("facultad"):

    case "MEDICINA":

       

      valor_credito=152000

      if colegio=="publico":

        pordesc=0.85

      elif colegio=="privado":

        pordesc=0.90

      else:

        print("Tipo de colegio NO VALIDO")

    case "INGENIERIA":



   

  if creditos>=1 and creditos<=12:

    pordesc=0.75

  elif creditos>=13 and creditos<=22:

    pordesc=1.00

  elif creditos>=23 and creditos<=26:

    pordesc=1.15

  else:

    print("Cantidad de çreditos invalida!")

   



t1_ejer()
