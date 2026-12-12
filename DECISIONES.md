# Registro de decisiones 
Inicio: 8:00 am · Fin de la Parte 1: <hora> · Fin: <hora>

## Decisiones
### D-01 Base de arquitectura
- **Tema:** arquitectura | diseño 
- **Contexto:** cree un app base de .net 10, ademas solicite crear una app de angular con la ultima versión, todo como un esqueleto base, arquitectura basada en features (Vertical slice), lo mismo que el front.
- **Alternativas consideradas:** Arquitectura en capas, arquitectura Vertical slice
- **Decisión:** Vertical slice
- **Por qué:** Decidi vertical slice debido a la facilidad de escalibidad en cuanto a las diferentes features que pueden surgir durante el desarrollo del proyecto, cada dto, servicio y repositorio va en su mismo feature, lo que permite mayor legibilidad del proyecto
- **Consecuencias y trade-offs:** Gano legibilidad del proyecto, sacrifico la implementación de otras arquitecturas que son mas usadas y comunes en el ambito del desarrollo.
- **Dónde se ve:** Componente Feature, contiene la raíz del proyecto

## Lo que dejé fuera y por qué

## Si tuviera más tiempo


### D-02 Implementación de Entidades reales, capa feature y reglas de negocio
- **Tema:** Creación de los endpoints POST, GET y Creación de entidades, 
- **Contexto:** Se crea los dos endpoints POST y GET, indicaciones a la IA de las reglas de negocio, ademas de las entidades y el flujo para el uso de ambos endpoints. 
- **Alternativas consideradas:** Creación manual, indicaciones a IA
- **Decisión:** indicaciones a IA
- **Por qué:** Decidi IA por la velocidad de creación de los archivos
- **Consecuencias y trade-offs:** Gano velocidad de creación de todos los archivos siguiente el flujo del proyecto, sacrifico tener contexto en la creación de cada archivo y su porque, ya que la IA toma la desición en la creación y nombre de cada archivo.
- **Dónde se ve:** Componente Features/Turnos

## Lo que dejé fuera y por qué

## Si tuviera más tiempo
Crearia parte los archivos manuales, daria indicaciones de nombre de archivos, metodos.



### D-03 Implementación de frontend
- **Tema:** Creación de pantalla para uso del cliente
- **Contexto:** Se crea una pantalla para permitir guardar los datos del usuario
- **Alternativas consideradas:** Creación manual, indicaciones a IA
- **Decisión:** indicaciones a IA
- **Por qué:** Decidi IA por la velocidad de creación de los archivos 
- **Consecuencias y trade-offs:** Gano velocidad de creación de todos los archivos siguiente el flujo del proyecto, sacrifico tener contexto en la creación de cada archivo y su porque, ya que la IA toma la desición en la creación y nombre de cada archivo.
- **Dónde se ve:** Componente Features/Turnos

## Lo que dejé fuera y por qué

## Si tuviera más tiempo
Crearia parte los archivos manuales, daria indicaciones de nombre de archivos, metodos.
creación de un componente de autenticación que permita validar el tipo de usuario