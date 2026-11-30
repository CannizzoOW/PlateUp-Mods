# Chicken Alfredo Soup

Adds a thick Chicken Alfredo soup as a selectable PlateUp main dish. It uses
PlateUp's vanilla pasta, flour, onion, soup pots, and serving bowls. Chicken,
garlic, butter, and heavy cream come from IngredientLib.

The white sauce pot uses PlateUp's vanilla cooked roux visual with an additional
cream surface, so no extra visual-only mod dependency is required.

## Recipe

1. Prepare a normal vanilla spaghetti pot, then add a second portion of
   uncooked spaghetti to it.
2. Add water and cook the double pasta pot. It visibly contains water until it
   is drained in a sink, after which it contains four vanilla pasta portions.
3. Make the white sauce using either route:
   - Quick route: add flour to a second pot, add one portion each of butter and
     heavy cream, then cook.
   - Fried roux route: add one butter portion to a second pot, add flour, cook
     the roux, then add one heavy-cream portion.
4. Cook chicken and chop it into shredded chicken.
5. Chop garlic twice until minced, then chop an onion.
6. Add one normal vanilla spaghetti portion from either pasta route to the
   cooked white sauce. A drained double-pasta pot supplies four actual vanilla
   cooked-pasta portions. Then add water, shredded chicken, minced garlic, and
   chopped onion.
7. Cook the soup, portion it directly into four soup bowls, and serve.

Each finished soup pot contains four servings. No plates are used and no dirty
plates are produced.

### Double soup batch

First prepare a double white sauce in one physical pot. For the quick route,
add two flour portions first, add two butter and two heavy-cream portions, then
cook. For the fried route, add two butter portions first, add two flour portions,
cook the roux, and add two heavy-cream portions. Add two cooked pasta portions
to the completed double sauce, followed by two each of water, shredded chicken,
minced garlic, and chopped onion. The double batch produces eight soup bowls and
takes 4.6 seconds to cook, which is 15% longer than the normal four-serving
batch.

## Dependencies

- KitchenLib
- IngredientLib
- Harmony

Dependency assets remain in their respective Workshop mods and are not bundled
with this project.

## Build

```powershell
dotnet build .\ChickenAlfredo.csproj -c Release
```

The project defaults to the standard Windows Steam paths. Override `GameDir`
and `WorkshopDir` as MSBuild properties if PlateUp is installed elsewhere.
