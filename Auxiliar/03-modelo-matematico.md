# 03 · Modelo matemático

Cada modelo responde a un problema del diagnóstico y está programado en una función o procedimiento de la base de datos o en un evento de la aplicación. Los ejemplos usan los datos de prueba del script 2.

## 1. Variables principales

| Variable | Símbolo | Origen en el sistema |
|---|---|---|
| Fecha de nacimiento | F_nac | `Integrantes.FechaNacimiento` |
| Persona con enfermedad / discapacidad | eᵢ, dᵢ (0 o 1) | `Integrantes.TieneEnfermedad`, `TieneDiscapacidad` |
| Comunidad rural | R (0 o 1) | `Comunidades.EsRural` |
| Cantidad de un lote | q | `Lotes.Cantidad` |
| Fecha de vencimiento | F_v | `Lotes.FechaVencimiento` |
| Stock mínimo | S_mín | `Articulos.StockMinimo` |
| Edad | a | `fn_Edad` |
| Puntaje de vulnerabilidad | P | `fn_PuntajeFamilia` |
| Días desde la última ayuda | Δt | `fn_DiasDesdeUltimaEntrega` |
| Stock de un lote en una sucursal | S(l, s) | `fn_StockLote` |
| Días para vencer | v(l) | `fn_DiasParaVencer` |
| Tipo de lote (V11) | T(l) | Pestaña Lotes de Inventario |
| Tipo de inmueble (V10) | I ∈ {Casa, Departamento} | `Familias.TipoInmueble` |

## 2. Edad

```
a = ⌊ (F_hoy − F_nac) / 365 ⌋
```

## 3. Puntaje de vulnerabilidad y prioridad

```
P = 2·N₀₋₅ + 1·N₆₋₁₇ + 2·N₆₀₊ + 2·E + 2·D + R
```

| Nivel | Rango de P |
|---|---|
| Baja | 0 – 1 |
| Media | 2 – 3 |
| Alta | 4 – 5 |
| Crítica | 6 o más |

Nivel final = nivel ajustado por un Supervisor (con motivo obligatorio), si existe; si no, el nivel calculado con P.

## 4. Stock por lote y sucursal

El stock **no se guarda**: se calcula a partir de los movimientos.

```
S(l, s) = donado + recibido − enviado − entregado − bajas      con  S(l, s) ≥ 0
```

## 5. Vencimiento, tipo de lote y regla FEFO

```
v(l) = F_v − F_hoy   (en días)

          ⎧ No perecedero   si F_v no existe
T(l)  =   ⎨ Vencido         si v(l) < 0
          ⎪ Por vencer      si 0 ≤ v(l) ≤ 30
          ⎩ Vigente         si v(l) > 30

l* = el lote vigente con stock que vence primero (FEFO)
```

`sp_AgregarArticuloEntrega` rechaza otro lote si existe uno que vence antes (error 50009) y nunca entrega un lote vencido (error 50007).

## 6. Frecuencia de ayuda

```
Entrega permitida   ⇔ Δt no existe  o  Δt ≥ 7      (si no, error 50006)
Familia por atender ⇔ Δt no existe  o  Δt ≥ 15
```

## 7. Regla de la dirección (V10)

La restricción `CK_Familias_Vivienda` es una proposición lógica:

```
(I = Departamento ∧ Edificio ≠ ∅ ∧ Piso ≠ ∅ ∧ N.º dpto ≠ ∅)  ∨  (I = Casa ∧ Edificio = ∅ ∧ Piso = ∅ ∧ N.º dpto = ∅)
```

## 8. Consumo y derivada

El stock se modela como función lineal del tiempo; la derivada es la velocidad de consumo (Stewart, 2012):

```
S(t) = S₀ − c·t        dS/dt = −c
t* = (S₀ − S_mín) / c   (día en que llega al stock mínimo)
```

![Proyección del stock de arroz](img/consumo.png)

## Referencias

Stewart, J. (2012). *Cálculo de una variable: Trascendentes tempranas* (7.ª ed.). Cengage Learning.
