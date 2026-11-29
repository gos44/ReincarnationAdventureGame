# Diseño base del juego: aventura de decisiones con combate por turnos

*Borrador 0.1 · Título del juego por definir*

## 1. Resumen de la idea

Es un juego de aventura por decisiones ambientado en **Isthyl**, un mundo de fantasía de cultivo donde el poder se desarrolla por dos caminos: el Aura o la Magia Elemental. El jugador recorre el mundo eligiendo qué hacer en cada situación, al estilo de *Life in Adventures*, y los enfrentamientos se resuelven por turnos: la velocidad decide quién actúa primero.

La historia parte de que el personaje **reencarna** en Isthyl. Los reencarnados nacen con una habilidad especial única que los vuelve mucho más peligrosos que cualquier habitante nativo. Antes de empezar, el jugador define quién es: su género, su raza, su camino de poder, su habilidad de reencarnado y su origen. Cada elección cambia los recursos con los que arranca y, en el futuro, las decisiones que tendrá disponibles.

## 2. Creación de personaje

Orden de las elecciones al empezar una partida:

1. **Género:** hombre o mujer.
2. **Raza:** humano (única opción por ahora; las demás razas de Isthyl llegan después).
3. **Clase:** guerrero (Camino del Aura) o mago (Camino del Arcano). No se pueden cultivar los dos caminos a la vez.
4. **Si es mago:** elige sus afinidades elementales, hasta 4.
5. **Habilidad de reencarnado:** elige una de 4 (Control del Tiempo, Dominio y Control de Bestias, Cuerpo Divino Bestial o Maestría del Arsenal Absoluto).
6. **Origen de reencarnación:** noble, mercader o campesino.
7. **Reino de nacimiento (propuesta):** dónde nace el personaje en Isthyl.

### Género

Elección de identidad del personaje (apariencia y trato en los diálogos). Queda pendiente decidir si tendrá algún efecto en la historia o será solo estético.

### Raza

Por ahora solo humano, la raza más numerosa de Isthyl y la que más magos de 2 o más afinidades produce. El mundo ya define otras cinco razas (ver Anexo A) que llegarán después, cada una con sus propios orígenes y decisiones. Conviene diseñar el sistema desde ya para que los orígenes y sus bonos sean datos configurables, así añadir razas no obliga a rehacer lo anterior.

### Clase

- **Guerrero (Camino del Aura):** pelea cuerpo a cuerpo con espada y armadura, y gasta **aura**. Avanza por 5 rangos, de Iniciado a Soberano de la Guerra.
- **Mago (Camino del Arcano):** usa hechizos y gasta **maná**. Avanza por 5 rangos, de Aprendiz a Magíster.

### Afinidades del mago

Isthyl tiene 7 elementos: Fuego, Agua, Tierra, Viento, Rayo, Luz y Oscuridad. El mago elige hasta 4. Luz y Oscuridad son excepcionales en el mundo, así que queda por definir si el jugador puede escogerlas desde el inicio.

### Habilidad de reencarnado

Todo reencarnado nace con una habilidad única y elige una de estas cuatro, sea guerrero o mago. Cada una mejora por tramos de nivel hasta el 50 (detalle en el Anexo C).

| Habilidad | Tipo | Idea central |
| --- | --- | --- |
| Control del Tiempo | Activa | Detiene el tiempo y da turnos extra |
| Dominio y Control de Bestias | Activa | Subyuga bestias derrotadas para controlarlas |
| Cuerpo Divino Bestial | Pasiva | El cuerpo evoluciona según un linaje de bestia (mágico, tanque o ágil) |
| Maestría del Arsenal Absoluto | Pasiva | Amplifica el arma, la armadura y los accesorios equipados |

## 3. Orígenes de reencarnación

Solo para humanos por ahora. Cada origen da un bono distinto:

| Origen | Bono base | Extra si es mago | Extra si es guerrero |
| --- | --- | --- | --- |
| Noble | +20 monedas +8% de maná o aura&#32; | Conoce 2 hechizos extra | Empieza en nivel 5 con una espada y una armadura decentes |
| Mercader | +50 monedas y 10% de descuento en todas las compras +10% de vida | Igual | Igual |
| Campesino | +10% de maná o aura y +8% de vida | Igual | Igual |

### Notas de balance (propuestas)

- El noble guerrero (nivel 5 más equipo) recibe un bono mucho más grande que el noble mago (dinero y dos hechizos). Hay que probarlo en partidas y ajustar para que los tres orígenes se sientan parecidos en valor.
- Para comparar bien los 20 monedas del noble con las 50 del mercader hace falta definir cuánto dinero tiene un personaje sin bonos.
- Idea opcional: que el origen también cambie algunos eventos. Por ejemplo, el noble recibe invitaciones especiales, el mercader consigue mejores tratos y el campesino reconoce plantas y recursos del camino.

### Reino de nacimiento (propuesta)

Cada reino de Isthyl puede ser el lugar de nacimiento del personaje y, a la vez, una barra de reputación (ver Anexo A). Para el humano, los reinos con población humana son el Imperio de Val-Ignis, la Liga de las Mareas y las Ciudades Libres de Amrak (Liga de las Arenas).

## 4. Estadísticas base

Cada camino usa su propio juego de estadísticas:

| Camino | Ataque | Defensa | Vida | Recurso |
| --- | --- | --- | --- | --- |
| Guerrero (Aura) | Fuerza Física | Defensa Física | Vida (HP) | Aura |
| Mago (Arcano) | Fuerza Mágica | Defensa Mágica | Por definir | Maná (MP) |

Los valores por rango están en el Anexo B. Los porcentajes del origen (maná o aura, vida) se aplican sobre estos valores base. El mago suma Velocidad de Casteo, y las habilidades de reencarnado añaden velocidades de movimiento y de ataque, resistencias física, mágica y elemental, y probabilidad y daño de crítico.

## 5. Sistema de combate por turnos

### Orden de turnos

Al empezar el combate, todos los participantes se ordenan por velocidad, de mayor a menor. Quien tiene más velocidad actúa primero. SI es empate será aleatorio.&#32;

### Acciones en el turno del jugador

| Acción | Qué hace |
| --- | --- |
| Huir | Intenta escapar del combate. Propuesta: la probabilidad depende de la velocidad del jugador frente a la del enemigo, y un objeto de huida la garantiza. |
| Ataque cuerpo a cuerpo | Golpe básico, sin gasto de maná ni aura. |
| Habilidades | Usa la habilidad de reencarnado y las habilidades de clase; las del guerrero gastan aura y todas pueden tener enfriamiento en turnos. |
| Hechizos (solo mago) | Gastan maná y dependen de la afinidad elegida. |
| Mochila | Permite usar objetos. |

### Mochila

Contiene sobre todo pociones (de vida y de maná o aura), objetos que quitan un efecto adverso y objetos de huida. Queda pendiente decidir si la mochila tiene límite de espacio.

### Efectos adversos

Estados negativos que sufre un personaje durante el combate (por ejemplo veneno, quemadura, parálisis o sueño; la lista final está por definir). Cada uno debe tener una duración y una forma de curarse, ya sea con un objeto de la mochila o esperando a que termine.

### Enfriamientos, turnos extra y bestias

- **Enfriamientos:** las habilidades se miden en turnos. Control del Tiempo arranca con 6 turnos de enfriamiento.
- **Turnos extra:** Control del Tiempo da de 1 a 5 turnos extra al jugador, según su nivel.
- **Domar bestias:** con Dominio y Control de Bestias, el jugador puede subyugar una bestia que haya quedado con 5% o menos de su vida máxima; si la bestia muere, la habilidad falla. Esto agrega una acción al menú cuando el enemigo cumple esa condición.

### Fin del combate

- **Victoria:** experiencia, monedas y botín.
- **Derrota:** Dependete  de las supvidas que tenga la persona en este caso seria 3 si se pierden las tres muerte ,en general cuando la persona pierde la pelea pierde 1/3 de la vida.

## 6. Ciclo de aventura

Fuera del combate, el juego avanza por eventos con decisiones:

- Se presenta una situación con texto y varias opciones.
- Cada elección tiene consecuencias: gana o pierde recursos, activa un combate o cambia el rumbo de la historia.
- Tipos de evento (propuesta): combate, tienda, hallazgo, descanso y decisión de historia.
- El jugador avanza por un recorrido de etapas hasta cumplir los objetivos de la historia.

Cada reino de Isthyl también funciona como barra de reputación: la reputación con cada facción desbloquea finales distintos (ver Anexo A).

## 7. Economía

Las monedas se ganan en combates y eventos, y se gastan en pociones, objetos y equipo. El descuento del mercader se aplica a todas las compras.

## 8. Visión a futuro

- Más razas, cada una con orígenes y decisiones propias.
- Más clases además de mago y guerrero.
- Más afinidades y habilidades.

## 9. Preguntas abiertas

1. ¿El mago elige sus afinidades libremente (de 1 a 4 entre los 7 elementos) o se sortean con las probabilidades del mundo? ¿Luz y Oscuridad están disponibles al empezar?
2. ¿Qué hechizos tiene cada afinidad y cuántos conoce el mago al empezar, además de los 2 extra del noble?
3. ¿Qué habilidades de clase tiene el guerrero además de la habilidad de reencarnado? ¿Elige arma o estilo de combate?
4. ¿Con cuánto dinero empieza un personaje sin bonos?
5. ¿Cómo se relacionan los niveles 1 a 50 con los 5 rangos de Aura y de Arcano? Por ejemplo, ¿el noble guerrero de nivel 5 sigue siendo Iniciado?
6. ¿Cuánta vida tiene un mago? La tabla del Camino del Arcano no incluye Vida.
7. ¿Qué estadística decide el orden de turnos: velocidad de movimiento, de ataque o de casteo?
8. ¿Cuánto dura un turno? Control del Tiempo equipara 0.5 segundos a 1 turno extra, pero su enfriamiento de 6 turnos equivale a 60 segundos.
9. En la derrota, ¿perder 1/3 de la vida significa perder una de las 3 vidas? ¿Cómo se recuperan?
10. ¿Qué reinos puede elegir un humano como lugar de nacimiento y qué efecto tiene en la partida?
11. ¿Cuál es el nombre final de la facción del desierto: Liga de las Arenas y Puerto Espina, o Ciudades Libres de Amrak?
12. ¿El género afecta la historia o es solo estético?
13. ¿Cómo se sube de nivel y qué se gana al hacerlo?
14. ¿En qué plataforma se jugará (móvil, PC) y cómo se mostrará: solo texto o con imágenes?

## 10. Próximos pasos

1. Definir los hechizos de cada uno de los 7 elementos.
2. Cerrar lo pendiente de las estadísticas: vida del mago, estadística de velocidad, relación entre nivel y rango, y duración del turno.
3. Definir las habilidades de clase del guerrero y si elige arma.
4. Fijar la fórmula de daño y armar una lista inicial de objetos y enemigos.
5. Escribir el primer capítulo de la historia del reencarnado, con un punto de partida por reino.
6. Hacer un prototipo del combate por turnos: orden por velocidad, huir, atacar, habilidades, mochila y derrota por vidas.

## Anexo A. El mundo de Isthyl

Isthyl se reparte en cuatro regiones habitadas, más las Mareas Desconocidas. Cada reino sirve como lugar de nacimiento del personaje y como barra de reputación que desbloquea finales distintos.

### Mapa

Mares del mapa: The Great Sundering Ocean (oeste), The Trigo Sea y The Burne (norte), The Val-Adona (sur) y The Eastcurrent Sea (este).

&#91;image: Mapa de Isthyl\]

&#91;image: image.png\]

### Razas

| Raza | Rasgos | Poder | En el juego |
| --- | --- | --- | --- |
| Humanos | La raza más numerosa y políticamente ambiciosa; sin ventajas físicas innatas | Mayor tasa de magos con 2 o más afinidades; dominan las academias formales de Aura | Jugable ahora |
| Elfos Salvajes (Silvanos) | Altos y esbeltos, con cicatrices rituales o corteza viva; absorben recuerdos al consumir carne o savia de árboles ancestrales | Arqueros de Aura y magos de Tierra, Agua y Viento | Futuro |
| Orcos | Cultura marcial basada en el honor, la forja y la supervivencia; musculatura densa | Prodigios del Camino del Guerrero (Aura) | Futuro |
| Hombres Bestia | Clanes por linaje: lupinos, felinos, úrsidos, reptilianos y aviares; sentidos agudos y afinidad con la fauna mágica | Sinergia con Control de Bestias y Cuerpo Divino Bestial | Futuro |
| Dragónidos | Humanoides altos con escamas finas, cuernos y sangre dracónica; aristócratas antiguos | Aura de alto nivel y afinidades puras de Fuego, Rayo o Luz | Futuro |
| Sangre de Titán o Nacidos de la Escarcha | De más de 2,20 m, con piel grisácea o azulada y resistencia natural al frío extremo; descendientes de gigantes primordiales | Cultivo extremo de Aura | Futuro (propuesta) |

### Reinos y facciones

| Reino o facción | Región | Raza dominante | Cultivo predominante | Tono de juego |
| --- | --- | --- | --- | --- |
| Barones de la Escarcha | Extremo Oeste helado | Sangre de Titán y hombres bestia | Aura (defensiva, de cuerpo) | Supervivencia brutal y honor feudal |
| Imperio de Val-Ignis | Continente Occidental (centro y sur) | Humanos | Mixto (academias de Aura y Magia) | Política imperial, caballería y nobleza |
| Concilio de las Raíces | Continente Occidental (este) | Elfos Salvajes | Magia natural y Aura ágil | Ritualismo ancestral, guerrilla y bosque |
| Clanes de la Selva | Continente Occidental (costa sur) | Hombres Bestia | Aura física y chamanismo | Caza de monstruos y dominio territorial |
| Hegemonía de Piedra de Sangre | Continente Central (montañas) | Orcos | Aura pura (ofensiva) | Conquista militar, forja y duelos |
| Ciudades Libres de Amrak (Liga de las Arenas) | Continente Central (desiertos y norte) | Mestiza (humanos y orcos) | Mercenario y contrabando mágico | Comercio, gremios y exploración de ruinas |
| Reino Dragónido | Continente Oriental (anillo) | Dragónidos | Magia elemental de alto rango | Alta fantasía arcana, linajes y misticismo |
| Liga de las Mareas | Continente Oriental (islas y sur) | Humanos y marinos | Magia de Agua y Viento, y navegación | Piratería, comercio marítimo y tesoros hundidos |

### Lugares clave por reino

- **Barones de la Escarcha:** confederación feudal de casas Sangre de Titán y clanes de hombres bestia polares (osos y lobos). Gobiernan desde fortalezas excavadas en los glaciares de The Frozen Reeds, patrullan The Shivering Forest y The Shattered Lands, y cazan monstruos marinos en The Great Sundering Ocean.
- **Imperio de Val-Ignis (Empire y Laurania):** la capital está junto al gran volcán activo; el calor geotérmico forja armas de Aura y entrena magos de Fuego y Tierra. Laurania es su granero y tierra de órdenes de caballería, y Westcliff Island es su fortaleza naval en el mar del sur.
- **Concilio de las Raíces (Aneying y Metosan):** territorio de los elfos salvajes, protegido con pactos de sangre con los árboles ancestrales. Mantiene una guerra fría constante contra el Imperio.
- **Clanes de la Selva (The Sprawling Wild):** confederación tribal de hombres bestia (jaguares, reptiles y aves) en la jungla meridional; maestros de la emboscada y el veneno.
- **Hegemonía de Piedra de Sangre (The Bloodstone Range):** imperio orco que extrae piedra de sangre, un mineral que amplifica el Aura. Obsidian Castle (capital militar del norte), Oredien Castle (sur) y Redstone Castle (costa sur) forman su triángulo defensivo.
- **Liga de las Arenas (The Amrak Basin, The Adrak Basin y Thornwood Port):** clanes nómadas de humanos del desierto, orcos exiliados y mercenarios que comercian reliquias. Thornwood Port es una ciudad-estado libre y neutral, llena de gremios de aventureros, contrabandistas y cazadores de recompensas.
- **Reino Dragónido (Dragonkin Kingdom y Dragonspine Peaks):** monarquía teocrática y marcial que custodia The Cradle of Stars, el mar interior circular formado por la caída de una estrella antigua y saturado de maná puro. Es la mayor potencia de Magia Elemental del mundo.
- **Liga de las Mareas (Archipelago of Tides, The Sunken Kingdom y Seadoom):** alianza de repúblicas corsarias con navegantes humanos y eruditos arcanos. Envían expediciones a los templos sumergidos de The Sunken Kingdom en busca de grimorios perdidos.

### Las Mareas Desconocidas

Zona oscura del océano (The Unknown Tides) a la que nadie se acerca, porque todo allí es distinto y peligroso. Casi nadie ha vuelto a contarlo; solo se sabe que nadie vive más de una semana, ya sea por enfermedades o por criaturas que atacan de noche.

## Anexo B. Sistema de poder

Isthyl tiene dos ramas de poder: Aura y Magia Elemental. La Resistencia Mágica protege contra toda la magia, de cualquier elemento. El reencarnado elige una rama y no puede cultivar las dos a la vez.

### Camino del Aura (guerrero)

Todas las personas pueden cultivar su Energía Vital, o Aura, peleando, matando o entrenando. Se enseña en academias y gremios.

| Rango | Fuerza Física | Defensa Física | Vida (HP) | Aura | Capacidades |
| --- | --- | --- | --- | --- | --- |
| 1. Iniciado | 20 - 40 | 15 - 30 | 500 - 800 | 100 | Manifestación tenue; envuelve puños o armas en una capa ligera de energía |
| 2. Oficial | 60 - 100 | 50 - 80 | 1,500 - 2,500 | 300 | Aura fría o primaria; resiste golpes contundentes y reacciona de forma sobrehumana |
| 3. Comandante | 150 - 250 | 120 - 200 | 4,000 - 6,000 | 700 | Aura densa y cálida; genera ondas de choque al pisar o bloquear |
| 4. Maestro de Guerra | 350 - 500 | 300 - 450 | 10,000 - 15,000 | 1,500 | Aura blanca pura; proyecta cortes de aire o energía a distancia |
| 5. Soberano de la Guerra o Santo | 800 - 1,200+ | 700 - 1,000 | 25,000 - 40,000+ | 3,000+ | Aura dorada o translúcida; su presencia altera el entorno físico |

### Camino del Arcano (mago)

Solo algunas personas nacen con el don de la magia, y no todas dominan todas las afinidades. Se enseña en academias o se hereda en familias. Los elementos son Fuego, Agua, Tierra, Viento, Rayo, Luz y Oscuridad (Muerte).

| Afinidades al nacer | Probabilidad |
| --- | --- |
| 2 | 50% |
| 3 | 33% |
| 4 | 10% |
| 1 (muy fuerte o muy débil) | 6% |
| Luz y Oscuridad a la vez | Menos de 1% |

| Rango | Fuerza Mágica | Defensa Mágica | Maná (MP) | Velocidad de casteo | Capacidades |
| --- | --- | --- | --- | --- | --- |
| 1. Aprendiz | 30 - 50 | 20 - 40 | 400 - 700 | +0% | Hechizos básicos de sus 1 o 2 afinidades nativas |
| 2. Mago Adepto | 90 - 150 | 70 - 110 | 1,200 - 2,000 | +10% | Moldea el elemento en formas complejas; el maná se regenera más rápido |
| 3. Archimago | 250 - 400 | 200 - 320 | 3,500 - 5,500 | +25% | Hechizos de área mediana (AOE); combina elementos si tiene varias afinidades |
| 4. Gran Magus | 600 - 900 | 500 - 750 | 8,000 - 12,000 | +40% | Altera leyes elementales menores; sus hechizos tienen nombre propio y devastan escudos mágicos comunes |
| 5. Magíster | 1,500 - 2,500+ | 1,200 - 2,000+ | 20,000 - 30,000+ | +60% | Catástrofes elementales a escala de ciudad; manipula la esencia pura de su afinidad |

## Anexo C. Habilidades de reencarnado

El jugador elige una de estas cuatro habilidades. Todas mejoran por tramos de nivel hasta el 50.

### Control del Tiempo

Detiene el tiempo para actuar sin oposición. Enfriamiento base: 6 turnos (60 segundos).

| Niveles | Tiempo detenido | Turnos extra |
| --- | --- | --- |
| 1 a 10 | 0.5 segundos | 1 |
| 11 a 20 | 1 segundo | 2 |
| 21 a 30 | 1.5 segundos | 3 |
| 31 a 47 | 2 segundos | 4 |
| 48 a 50 | 3 segundos | 5 |

### Dominio y Control de Bestias

Subyuga una bestia derrotada, pero solo si queda con 5% o menos de su vida máxima; si muere, la habilidad falla. Solo funciona con bestias de nivel igual o menor al del reencarnado. Puede usar bestias normales o bestias jefe, pero no ambos tipos a la vez.

| Niveles | Bestias normales (máx.) | Bestias jefe (máx.) |
| --- | --- | --- |
| 1 a 19 | 1 | 1 |
| 20 a 34 | 2 | 1 |
| 35 a 44 | 2 | 2 |
| 45 a 50 | 3 | 3 |

### Cuerpo Divino Bestial

Al empezar en el nivel 1, el jugador elige un linaje base: Kitsune (mágico y versátil), Basilisco Menor (tanque) o Huargo (ágil y multifuncional). El linaje evoluciona por tramos de nivel. F. = Fuerza, Def. = Defensa, res. = resistencia.

| Niveles | Rama mágica (Kitsune) | Rama tanque (Basilisco) | Rama ágil (Huargo) |
| --- | --- | --- | --- |
| 1 a 10 | **Kitsune o Zorro Astral:** +10 F. Mágica, +5 vel. de casteo; los hechizos de luz o energía gastan 5% menos de maná | **Basilisco Menor:** +10 F. Física, +20 Def. Física; inmune a derribo menor | **Huargo o Lobo Sombrío:** +10 vel. de movimiento, +5 F. Física, +5 F. Mágica; +10% de crítico en ataques básicos o habilidades rápidas |
| 11 a 20 | +40 Def. Mágica, +35 F. Mágica; regenera 3% del maná máximo por turno | +40 Def. Física, +35 F. Física; al recibir daño acumulado, escudo del 5% de la vida máxima | +45 vel. de ataque y casteo, +20 F. Física, +20 F. Mágica; -5% de enfriamientos |
| 21 a 30 | +60 F. Mágica, +55 Def. Mágica; ignora 5% de la res. mágica enemiga | +60 F. Física, +55 Def. Física; +10% de vida máxima, +15% de res. mágica, +10% de res. elemental | +40 F. Física, +40 F. Mágica, +35 vel. de movimiento; +25% de daño crítico con cualquier habilidad |
| 31 a 47 | **Espíritu Místico:** +90 F. Mágica y +20% a la F. Mágica base; ignora 10% de la res. mágica enemiga; +25% de res. mágica y +20% de res. elemental | **Behemoth Blindado:** +90 F. Física y +30% de vida máxima; +25% de res. física y +20% de res. mágica | **Alfa de las Sombras:** +65 F. Física, +65 F. Mágica y +35% de vel. de ataque y casteo; +15% de res. física y +15% de res. mágica |
| 48 a 50 | **Dragón Celestial:** +120 F. Mágica, +80 Def. Mágica, +35% de F. Mágica y +20% de penetración mágica; +30% de res. mágica y +20% de reducción de daño de estados alterados. Pasiva *Aliento Primordial*: sus hechizos de área reducen 20% las res. elementales del objetivo | **Hidra Abisal:** +120 F. Física, +80 Def. Física, +45% de vida máxima y +35% de daño físico base; +35% de res. física, +20% de res. a aturdimiento y retroceso, +20% de res. mágica. Pasiva *Regeneración Mítica*: regenera 5.5% de la vida máxima por turno en combate | **Eidolon Astral:** +80 F. Física, +80 F. Mágica, +60 vel. global, +30% de crítico y +25% de daño crítico; +20% de res. física y +20% de res. mágica. Pasiva *Fulgor Fantasmal*: cada golpe no crítico da +2.5% de crítico, hasta 15 veces; no se reinicia en combate |

### Maestría del Arsenal Absoluto

Pasiva que analiza la calidad, el peso y la naturaleza del equipo (arma principal, armadura y accesorios) y amplifica sus atributos. Tiene tres vías: ofensiva, defensiva y versátil.

| Niveles | Vía ofensiva | Vía defensiva | Vía versátil |
| --- | --- | --- | --- |
| 1 a 10 | +10% al ataque base del arma; +10% de experiencia al derrotar enemigos | +15% a la defensa de cada pieza de armadura; bono de vida igual al 10% de la defensa o peso total del equipo defensivo | +5% al ataque y a la defensa de todo el equipo; -10% a los requisitos de nivel o estadísticas del equipo avanzado |
| 11 a 20 | +20% al valor del arma y +10 de Fuerza base; un crítico con el arma da +15% de vel. de ataque o casteo durante 1 turno (reemplaza el bono de experiencia) | +30% a la defensa de la armadura y +15 de Defensa base; los críticos recibidos hacen 10% menos de daño | +12% a los atributos de todas las piezas; convierte 10% de la defensa total en ataque, y viceversa |
| 21 a 30 | El bono de ataque del arma se duplica (x2); ignora 10% de la armadura o resistencia del objetivo | El bono de defensa de la armadura se duplica (x2) y da +35 de Defensa base; regenera 1% de la defensa total por turno (tope: 20% de la vida máxima) | El bono de los accesorios se duplica y suma +25% a las estadísticas del arma y la armadura; -8% de enfriamientos |
| 31 a 47 | **Hoja Primordial:** daño base del arma x2.5; +15% a la Fuerza global; +15% de res. general y +10% de penetración contra enemigos acorazados | **Fortaleza Inquebrantable:** defensa de las armaduras x2.5; +20% de vida máxima y +45 de Defensa base; +25% de res. física y +20% de res. mágica | **Arsenal Arcano-Marcial:** armas y armaduras x2; +12% a la vel. de movimiento, ataque y casteo; +15% a todas las res. |
| 48 a 50 | **Arsenal del Dios de la Guerra:** ataque del arma x3 y +30% a la Fuerza global; +25% de res. total y -20% de daño crítico recibido. Pasiva *Golpe Cataclísmico*: cada ataque emite una onda de energía del 15% del daño infligido, en radio corto | **Bastión del Titán Imparable:** defensa de la armadura x3, +35% de vida máxima y +20% a la curación recibida; +40% de res. física y +30% de res. mágica. Pasiva *Muralla Viviente*: sin aturdimiento, derribo ni ralentización mientras el equipo conserve su durabilidad | **Arsenal del Monarca Versátil:** armas, armaduras y accesorios x2, y +80 a Fuerza Física, Fuerza Mágica, Defensa Física y Defensa Mágica; +20% de crítico y +20% de vel. de acción; +30% de res. equilibrada. Pasiva *Resonancia Perfecta*: al cambiar de habilidad o infligir daño, reduce 1.5 segundos los enfriamientos globales |
