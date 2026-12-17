# Control de Inventario

Manuel de jesus ortiz flores 2026-0673

# Control de Inventario - Almacén La Económica

Aplicación de escritorio desarrollada en **C# (Windows Forms)** para el registro y control básico de inventario de un producto, permitiendo gestionar entradas, salidas, validaciones y alertas de stock mínimo.

## Funcionalidades

* **Registro de producto:** Permite ingresar código (3 dígitos numéricos), nombre del producto, costo unitario, existencia inicial y stock mínimo.
* **Validaciones de entrada:** Verifica los datos mediante `ErrorProvider` y mensajes de alerta antes de registrar o aplicar movimientos.
* **Movimientos de inventario:**
  * **Entrada:** Suma unidades a la existencia actual.
  * **Salida:** Resta unidades previa confirmación del usuario y valida que no supere la existencia disponible.
* **Cálculo automático:** Muestra la existencia actual y el valor total del inventario (`Existencia × Costo`) en pesos dominicanos (`RD$`).
* **Alerta de reposición:** Avisa cuando la existencia es menor o igual al stock mínimo establecido.
* **Nuevo producto / Salir:** Limpia los campos para registrar otro producto o cierra la aplicación previa confirmación.

<img width="1920" height="1080" alt="Captura de pantalla (106)" src="https://github.com/user-attachments/assets/6cc230b8-33a3-42f0-a3bf-8ad7e1726b6b" />
<img width="1920" height="1080" alt="Captura de pantalla (105)" src="https://github.com/user-attachments/assets/0411a549-0840-46fb-a0e9-93d2bb4d6820" />
<img width="1920" height="1080" alt="Captura de pantalla (104)" src="https://github.com/user-attachments/assets/5ce8a806-4520-4f76-9f42-6c661f34cf19" />
<img width="1920" height="1080" alt="Captura de pantalla (103)" src="https://github.com/user-attachments/assets/de6f3289-81cb-401f-a9e8-90096850f8bd" />
<img width="1920" height="1080" alt="Captura de pantalla (102)" src="https://github.com/user-attachments/assets/ada5a1db-6b4d-42e9-a527-42b3f6af117a" />



