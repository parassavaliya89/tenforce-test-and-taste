namespace Test_Taste_Console_Application.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters =
            BodiesUri + "?data=id,semiMajorAxis,moons,moon,rel&filter[]=isPlanet,neq,false";

        public const string GetAllMoonsWithMassQueryParameters = BodiesUri +
                                               "?data=id,mass,massValue,massExponent,avgTemp&filter[]=aroundPlanet,gt,null";

        // Used by PlanetService to load all moon temperatures in one request.
        public const string GetAllBodiesWithTemperatureQueryParameters =
            BodiesUri + "?data=id,avgTemp";

        public const string GetMoonByIdQueryParameters = BodiesUri + "/";
    }
}
