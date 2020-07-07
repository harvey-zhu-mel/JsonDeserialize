using JsonDeserialize;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Priority;

namespace JsonDeserialize.Tests
{
    public class JsonDeserializerFixture
    {       
        public People SimpleJson { get; set; }
        public List<People> ComplexJson { get; set; }
    }

    [TestCaseOrderer(PriorityOrderer.Name, PriorityOrderer.Assembly)]
    public class JsonDeserializerTests : IClassFixture<JsonDeserializerFixture>
    {
        private readonly JsonDeserializerFixture fixture;
        private readonly string JsonString = @"{""name"":""Bob"",""gender"":""Male"",""age"":23,""pets"":[{""name"":""Garfield"",""type"":""Cat""},{""name"":""Fido"",""type"":""Dog""}]}";
        private readonly string JsonArrayString = @"[{""name"":""Bob"",""gender"":""Male"",""age"":23,""pets"":[{""name"":""Garfield"",""type"":""Cat""},{""name"":""Fido"",""type"":""Dog""}]},{""name"":""Jennifer"",""gender"":""Female"",""age"":18,""pets"":[{""name"":""Garfield"",""type"":""Cat""}]},{""name"":""Steve"",""gender"":""Male"",""age"":45,""pets"":null},{""name"":""Fred"",""gender"":""Male"",""age"":40,""pets"":[{""name"":""Tom"",""type"":""Cat""},{""name"":""Max"",""type"":""Cat""},{""name"":""Sam"",""type"":""Dog""},{""name"":""Jim"",""type"":""Cat""}]},{""name"":""Samantha"",""gender"":""Female"",""age"":40,""pets"":[{""name"":""Tabby"",""type"":""Cat""}]},{""name"":""Alice"",""gender"":""Female"",""age"":64,""pets"":[{""name"":""Simba"",""type"":""Cat""},{""name"":""Nemo"",""type"":""Fish""}]}]";


        public JsonDeserializerTests(JsonDeserializerFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact, Priority(1)]
        public void Can_Deserialize_Json()
        {
            fixture.SimpleJson = JsonExtensions.DeserializeJson(JsonString);
        }

        [Fact, Priority(1)]
        public void Can_Deserialize_JsonArray()
        {
            fixture.ComplexJson = JsonExtensions.DeserializeArray(JsonArrayString);
        }


        [Fact, Priority(2)]
        public void Deserialize_Json_has_correct_values()
        {
            Assert.Equal("Bob", fixture.SimpleJson.Name);
            Assert.Equal("Male", fixture.SimpleJson.Gender);
            Assert.Equal(23, fixture.SimpleJson.Age);
            Assert.Equal("Garfield", fixture.SimpleJson.Pets[0].Name);
            Assert.Equal("Cat", fixture.SimpleJson.Pets[0].Type);
            Assert.Equal(2, fixture.SimpleJson.Pets.Length);
        }

        [Fact, Priority(2)]
        public void Deserialize_JsonArray_has_correct_values()
        {
            Assert.Equal("Bob", fixture.ComplexJson[0].Name);
            Assert.Equal("Male", fixture.ComplexJson[0].Gender);
            Assert.Equal(23, fixture.ComplexJson[0].Age);
            Assert.Equal("Garfield", fixture.ComplexJson[0].Pets[0].Name);
            Assert.Equal("Cat", fixture.ComplexJson[0].Pets[0].Type);
            Assert.Equal(2, fixture.ComplexJson[0].Pets.Length);
            Assert.Equal(6, fixture.ComplexJson.Count);
        }
    }
}
