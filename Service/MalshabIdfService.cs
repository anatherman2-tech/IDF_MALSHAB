using IDF_MALSHAB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MalshabIdfService: IMalshabIdfService
    {
        string uri;
        public HttpClient client;
        public MalshabIdfService()
        {
            uri = "http://localhost:5004";
            client = new HttpClient();
        }
        //cities===========================
        public async Task<CitiesList> GetAllCities()
        {
            return await client.GetFromJsonAsync<CitiesList>(uri + "/api/values/SelectAllCities");
        }
        public async Task<int> DeleteOneCities(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteCity/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneCities(Cities city)
        {
            return (await client.PostAsJsonAsync<Cities>(uri + "/api/values/InsertCity/",city)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneCities(Cities city)
        {
            return (await client.PutAsJsonAsync<Cities>(uri + "/api/values/UpdateCity/",city)).IsSuccessStatusCode ? 1 : 0;

        }
        //SubjectsType========================
        public async Task<SubjectsTypeList> GetAllSubjectsTypes()
        {
            return await client.GetFromJsonAsync<SubjectsTypeList>(uri + "/api/values/SelectAllSubjectsTypes");
        }
        public async Task<int> DeleteOneSubjectsType(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteSubjectsType/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneSubjectsType(SubjectsType subjectType)
        {
            return (await client.PostAsJsonAsync<SubjectsType>(uri + "/api/values/InsertSubjectsType/", subjectType)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneSubjectsType(SubjectsType subjectType)
        {
            return (await client.PutAsJsonAsync<SubjectsType>(uri + "/api/values/UpdateSubjectsType/", subjectType)).IsSuccessStatusCode ? 1 : 0;
        }


        //RecordsType========================
        public async Task<RecordsTypeList> GetAllRecordsTypes()
        {
            return await client.GetFromJsonAsync<RecordsTypeList>(uri + "/api/values/SelectAllRecordsTypes");
        }
        public async Task<int> DeleteOneRecordsType(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteRecordsType/" + id)).IsSuccessStatusCode ? 1 : 0;////////מאיפה השם של השאילתה הכתומה מגיעה והאם זה שאילתץה
        }
        public async Task<int> InsertOneRecordsType(RecordsType recordType)
        {
            return (await client.PostAsJsonAsync<RecordsType>(uri + "/api/values/InsertRecordsType/", recordType)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneRecordsType(RecordsType recordType)
        {
            return (await client.PutAsJsonAsync<RecordsType>(uri + "/api/values/UpdateRecordsType/", recordType)).IsSuccessStatusCode ? 1 : 0;
        }


        //StatusType========================
        public async Task<StatusTypeList> GetAllStatusTypes()
        {
            return await client.GetFromJsonAsync<StatusTypeList>(uri + "/api/values/SelectAllStatusTypes");
        }
        public async Task<int> DeleteOneStatusType(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteStatusType/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneStatusType(StatusType statusType)
        {
            return (await client.PostAsJsonAsync<StatusType>(uri + "/api/values/InsertStatusType/", statusType)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneStatusType(StatusType statusType)
        {
            return (await client.PutAsJsonAsync<StatusType>(uri + "/api/values/UpdateStatusType/", statusType)).IsSuccessStatusCode ? 1 : 0;
        }


        //ArmyTasksType========================
        public async Task<ArmyTasksTypeList> GetAllArmyTasksTypes()
        {
            return await client.GetFromJsonAsync<ArmyTasksTypeList>(uri + "/api/values/SelectAllArmyTasksTypes");
        }
        public async Task<int> DeleteOneArmyTasksType(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteArmyTasksType/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneArmyTasksType(ArmyTasksType armyTasksType)
        {
            return (await client.PostAsJsonAsync<ArmyTasksType>(uri + "/api/values/InsertArmyTasksType/", armyTasksType)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneArmyTasksType(ArmyTasksType armyTasksType)
        {
            return (await client.PutAsJsonAsync<ArmyTasksType>(uri + "/api/values/UpdateArmyTasksType/", armyTasksType)).IsSuccessStatusCode ? 1 : 0;
        }


        //Person========================
        public async Task<PersonList> GetAllPersons()
        {
            return await client.GetFromJsonAsync<PersonList>(uri + "/api/values/SelectAllPersons");
        }
        public async Task<int> DeleteOnePerson(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeletePerson/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOnePerson(Person person)
        {
            return (await client.PostAsJsonAsync<Person>(uri + "/api/values/InsertPerson/", person)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOnePerson(Person person)
        {
            return (await client.PutAsJsonAsync<Person>(uri + "/api/values/UpdatePerson/", person)).IsSuccessStatusCode ? 1 : 0;
        }


        //Malshab========================
        public async Task<MalshabList> GetAllMalshab()
        {
            return await client.GetFromJsonAsync<MalshabList>(uri + "/api/values/SelectAllMalshab");
        }
        public async Task<int> DeleteOneMalshab(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteMalshab/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneMalshab(Malshab malshab)
        {
            return (await client.PostAsJsonAsync<Malshab>(uri + "/api/values/InsertMalshab/", malshab)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneMalshab(Malshab malshab)
        {
            return (await client.PutAsJsonAsync<Malshab>(uri + "/api/values/UpdateMalshab/", malshab)).IsSuccessStatusCode ? 1 : 0;
        }


        //ArmyPerson========================
        public async Task<ArmyPersonList> GetAllArmyPersons()
        {
            return await client.GetFromJsonAsync<ArmyPersonList>(uri + "/api/values/SelectAllArmyPersons");
        }
        public async Task<int> DeleteOneArmyPerson(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteArmyPerson/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneArmyPerson(ArmyPerson armyPerson)
        {
            return (await client.PostAsJsonAsync<ArmyPerson>(uri + "/api/values/InsertArmyPerson/", armyPerson)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneArmyPerson(ArmyPerson armyPerson)
        {
            return (await client.PutAsJsonAsync<ArmyPerson>(uri + "/api/values/UpdateArmyPerson/", armyPerson)).IsSuccessStatusCode ? 1 : 0;
        }


        //Parent========================
        public async Task<ParentList> GetAllParents()
        {
            return await client.GetFromJsonAsync<ParentList>(uri + "/api/values/SelectAllParents");
        }
        public async Task<int> DeleteOneParent(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteParent/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneParent(Parent parent)
        {
            return (await client.PostAsJsonAsync<Parent>(uri + "/api/values/InsertParent/", parent)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneParent(Parent parent)
        {
            return (await client.PutAsJsonAsync<Parent>(uri + "/api/values/UpdateParent/", parent)).IsSuccessStatusCode ? 1 : 0;
        }


        //GradesForArmyTasks========================
        public async Task<GradesForArmyTasksList> GetAllGradesForArmyTasks()
        {
            return await client.GetFromJsonAsync<GradesForArmyTasksList>(uri + "/api/values/SelectAllGradesForArmyTasks");
        }
        public async Task<int> DeleteOneGradesForArmyTasks(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteGradeForArmyTask/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneGradesForArmyTasks(GradesForArmyTasks grade)
        {
            return (await client.PostAsJsonAsync<GradesForArmyTasks>(uri + "/api/values/InsertGradeForArmyTask/", grade)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneGradesForArmyTasks(GradesForArmyTasks grade)
        {
            return (await client.PutAsJsonAsync<GradesForArmyTasks>(uri + "/api/values/UpdateGradeForArmyTask/", grade)).IsSuccessStatusCode ? 1 : 0;
        }


        //RecordsForMalshab========================
        public async Task<RecordsForMalshabList> GetAllRecordsForMalshab()
        {
            return await client.GetFromJsonAsync<RecordsForMalshabList>(uri + "/api/values/SelectAllRecordsForMalshab");
        }
        public async Task<int> DeleteOneRecordsForMalshab(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteRecordForMalshab/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneRecordsForMalshab(RecordsForMalshab record)
        {
            return (await client.PostAsJsonAsync<RecordsForMalshab>(uri + "/api/values/InsertRecordForMalshab/", record)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneRecordsForMalshab(RecordsForMalshab record)
        {
            return (await client.PutAsJsonAsync<RecordsForMalshab>(uri + "/api/values/UpdateRecordForMalshab/", record)).IsSuccessStatusCode ? 1 : 0;
        }


        //SubjectsForMalshab========================
        public async Task<SubjectsForMalshabList> GetAllSubjectsForMalshab()
        {
            return await client.GetFromJsonAsync<SubjectsForMalshabList>(uri + "/api/values/SelectAllSubjectsForMalshab");
        }
        public async Task<int> DeleteOneSubjectsForMalshab(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteSubjectForMalshab/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneSubjectsForMalshab(SubjectsForMalshab subject)
        {
            return (await client.PostAsJsonAsync<SubjectsForMalshab>(uri + "/api/values/InsertSubjectForMalshab/", subject)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneSubjectsForMalshab(SubjectsForMalshab subject)
        {
            return (await client.PutAsJsonAsync<SubjectsForMalshab>(uri + "/api/values/UpdateSubjectForMalshab/", subject)).IsSuccessStatusCode ? 1 : 0;
        }


        //ParentForMalshab========================
        public async Task<ParentForMalshabList> GetAllParentsForMalshab()
        {
            return await client.GetFromJsonAsync<ParentForMalshabList>(uri + "/api/values/SelectAllParentsForMalshab");
        }
        public async Task<int> DeleteOneParentForMalshab(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteParentForMalshab/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertOneParentForMalshab(ParentForMalshab parentForMalshab)
        {
            return (await client.PostAsJsonAsync<ParentForMalshab>(uri + "/api/values/InsertParentForMalshab/", parentForMalshab)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateOneParentForMalshab(ParentForMalshab parentForMalshab)
        {
            return (await client.PutAsJsonAsync<ParentForMalshab>(uri + "/api/values/UpdateParentForMalshab/", parentForMalshab)).IsSuccessStatusCode ? 1 : 0;
        }

    }
}
