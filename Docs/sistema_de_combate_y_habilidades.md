# Sistema de Combate y Habilidades

## 1. Fórmulas Matemáticas del Combate

Estas fórmulas están calibradas con los rangos numéricos de tu tabla de poder (desde Iniciado/Aprendiz hasta Soberano/Magíster) para que los combates duren entre 5 y 9 turnos:

* **Daño Físico o Mágico Base:**
  $$\text{Daño Base} = \max\Big(5,\; (\text{Ataque} \times 2.5 \times \text{MultiplicadorHabilidad}) - \text{DefensaObjetivo}\Big)$$

* **Aplicación de Crítico y Resistencias:**
  $$\text{Daño Final} = \text{Daño Base} \times \text{MultCrítico} \times (1 - \%\text{ResistenciaObjetivo})$$
  * *Valores base sin bonos:* 5% de probabilidad de crítico y 1.5x (150%) de daño crítico.

* **Velocidad (VEL) y Probabilidad de Huir:**
  * **VEL base:** Guerrero inicia con 15 y Mago con 18 (+2 por cada nivel subido). La Velocidad de Casteo/Ataque se suma como porcentaje a la VEL al calcular el orden de turno.
  * **Probabilidad de Huida:** $50\% + [(\text{VEL}_{\text{Jugador}} - \text{VEL}_{\text{Enemigo}}) \times 3\%]$ *(mínimo 15%, máximo 90%)*.

* **Progresión por Nivel (1 al 50):**
  * Cada 10 niveles se asciende de rango. Dentro de cada tramo de 10 niveles, las estadísticas base (Vida, Ataque, Defensa) suben de forma lineal desde el valor mínimo hasta el máximo de ese rango.

---

## 2. Estados Adversos Base

Para resolver la sección de efectos negativos en combate, este conjunto cubre todas las sinergias con las habilidades iniciales:

| Estado | Duración | Efecto por turno | Forma de cura |
| :--- | :--- | :--- | :--- |
| **Quemadura** | 2 turnos | Inflige daño mágico continuo igual al 6% de la Vida Máxima del afectado | Poción purificadora o hechizo de Agua |
| **Sangrado** | 3 turnos | Inflige daño físico continuo igual al 5% de la Vida Máxima del afectado | Vendaje / Poción de vida |
| **Aturdimiento** | 1 turno | El afectado pierde su siguiente turno por completo | Esperar 1 turno *(inmune con Muralla Viviente o Basilisco)* |
| **Parálisis** | 2 turnos | Reduce la VEL un 30% y da un 25% de probabilidad de fallar la acción | Poción purificadora |
| **Ceguera** | 2 turnos | Reduce la probabilidad de acierto de ataques y hechizos en un 25% | Poción purificadora |
| **Debilidad** | 2 turnos | Reduce el Ataque (Físico y Mágico) del afectado en un 20% | Poción purificadora o Luz |

---

## 3. Habilidades Base del Guerrero (Camino del Aura)

Además del **Ataque cuerpo a cuerpo** (0 de Aura, multiplicador 1.0x), el guerrero aprende estas 4 técnicas en rango Iniciado:

| Habilidad | Costo | Enfriamiento | Efecto en combate |
| :--- | :--- | :--- | :--- |
| **Tajo de Aura** | 15 Aura | 1 turno | Envuelve el arma en energía vital e inflige 145% de Fuerza Física |
| **Guardia Férrea** | 20 Aura | 3 turnos | Aumenta la Defensa Física un +40% durante 2 turnos |
| **Golpe Atronador** | 25 Aura | 3 turnos | Inflige 125% de Fuerza Física y tiene 50% de probabilidad de aplicar Aturdimiento |
| **Pulso Vital** | 30 Aura | 4 turnos | Canaliza aura interna para recuperar el 15% de la Vida Máxima |

---

## 4. Hechizos Iniciales del Mago (Rango Aprendiz)

El mago recibe 2 hechizos iniciales de sus afinidades elegidas (o 4 si tiene el origen Noble):

| Elemento | Hechizo 1 (Básico / Uso frecuente) | Hechizo 2 (Técnica / Enfriamiento) |
| :--- | :--- | :--- |
| **Fuego** | **Ascua Ígnea** (25 MP, CD 0): 120% F. Mágica + 35% prob. de Quemadura | **Estallido Carmesí** (50 MP, CD 2): 165% F. Mágica de daño directo |
| **Agua** | **Chorro Presurizado** (25 MP, CD 0): 115% F. Mágica y reduce la VEL enemiga un 15% (2 turnos) | **Manto de Marea** (45 MP, CD 3): Restaura 18% de Vida Máxima y limpia 1 estado adverso |
| **Tierra** | **Lanza de Roca** (30 MP, CD 0): 130% F. Mágica; ignora 15% de la Defensa Mágica | **Muralla Telúrica** (45 MP, CD 3): Crea un escudo igual al 20% de la Vida Máxima (2 turnos) |
| **Viento** | **Filo de Vendaval** (25 MP, CD 0): 115% F. Mágica con +15% de probabilidad de crítico | **Paso de Céfiro** (40 MP, CD 3): Aumenta la VEL un +30% (2 turnos) y esquiva el siguiente ataque básico |
| **Rayo** | **Descarga Estática** (30 MP, CD 0): 125% F. Mágica + 30% prob. de Parálisis | **Lanza Relámpago** (55 MP, CD 2): 170% F. Mágica (+25% de daño extra si el enemigo sufre Parálisis) |
| **Luz** | **Destello Sagrado** (30 MP, CD 0): 120% F. Mágica + 40% prob. de Ceguera | **Bendición del Alba** (50 MP, CD 3): Restaura 22% de Vida Máxima y da +15% de Resistencia Mágica (2 turnos) |
| **Oscuridad** | **Toque Marchito** (30 MP, CD 0): 115% F. Mágica + aplica Debilidad (2 turnos) | **Sifón Sombrío** (50 MP, CD 2): 140% F. Mágica y cura al mago por el 30% del daño infligido |