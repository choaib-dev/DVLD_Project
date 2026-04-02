using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using data_layer;

namespace businessLayer
{
    public class clsApplicationTypes
    {

        public class Application
        {
            public int appID, status, type, person, userid;
            public decimal fees;
            public DateTime app = new DateTime(), statusDate = new DateTime();





        }


        public class test
        {
            public int fees, id;
            public string title, description;

        }


        public class License
        {
            public int AppID, DriID, licClass, IssuReason, user, licID;
            public DateTime issu, expir;
            public string Notes;
            public decimal fees;
            public bool isAct;


        }



        public Application app = new Application();

        public test t = new test();

        public License l = new License();


        public static DataTable getAll()
        {


            return clsdataApplication.GetAllappTypes();
        }


        public static DataTable getAllTest()
        {

            return clsdataApplication.GetAlltestTypes();
        }


        public static DataTable getLicenseClasses()
        {

            return clsdataApplication.getlicenseClasses();

        }


        public static bool checkPersonApp(int id, int type, int licType)
        {

            DataTable table = clsdataApplication.checkPersonAplications(id, type);

            foreach (DataRow r in table.Rows)
            {
                if (clsdataApplication.checklocalL((int)r[0], licType))
                    return true;

            }

            return false;

        }


        public static DataTable getAllApps()
        {

            return clsdataApplication.getallApps();
        }


        public static int addApp(int pid, DateTime date, int type, int status, DateTime ldate, float fees, int userid, int b, ref int LDLID)
        {
            int id = clsdataApplication.addAplication(pid, date, type, status, ldate, fees, userid);
            if (id != -1)
                LDLID = clsdataApplication.addLicApp(id, b);

            return id;


        }


        public static bool deleteApp(int id)
        {
            if (clsdataApplication.deleteLicApp(id))
                return clsdataApplication.deleteApp(id);

            return false;
        }


        public static bool changeStatus(int id, int stat)
        {
            return clsdataApplication.changeStatus(id, stat);
        }


        public static bool checkStatus(int id, int stat)
        {
            return clsdataApplication.checkStatus(id, stat);
        }


        public static string getLicenseClassbyAppid(int id)
        {

            return clsdataApplication.getLicenseclass(id);
        }
        public static string getLicenseClassbyClass(int cls)
        {

            return clsdataApplication.getLicenseclassByClass(cls);
        }

        public static int getlicenseDApidbyAppid(int id)
        {

            return clsdataApplication.getLocalDLIDbyAppID(id);
        }


        public bool getApplicationInfo(int appid)
        {

            int a = 0, b = 0, c = 0, d = 0, e = 0;
            decimal k = 0;
            DateTime a1 = new DateTime(), b1 = new DateTime();

            if (clsdataApplication.getAppInfo(appid, ref a, ref a1, ref b, ref c, ref b1, ref k, ref e))
            {
                app.person = a;

                app.app = a1;
                app.type = b;
                app.status = c;
                app.statusDate = b1;
                app.fees = k;


                app.userid = e;
                return true;
            }

            return false;

        }


        public static string getAppType(int typeid)
        {



            return clsdataApplication.getAppType(typeid);


        }


        public static DataTable getAppointment(int id, int test)
        {

            return clsdataApplication.getAppointments(id, test);

        }




        public static int getPassedTests(int appid)
        {

            return clsdataApplication.getPassedTestes(appid);
        }



        public static bool checkIfhadtestapp(int dlid, int type)
        {

            return clsdataApplication.checkIfhadTestAppo(dlid, type);
        }

        public static bool addAppointment(int test, int dlid, DateTime date, decimal fees, int user, bool locked)
        {

            return clsdataApplication.AddAppointment(test, dlid, date, fees, user, locked);

        }


        public static bool passedTests(int oppTestID, int Test)
        {

            return clsdataApplication.passedTest(oppTestID, Test);




        }



        public static string getLicensebyDLAID(int dlaid)
        {

            return clsdataApplication.getApplicationClassbyDLAID(dlaid);
        }


        public static int getApplicationIDbydlaid(int dlaid)
        {


            return clsdataApplication.getApplicationIDbyDLAID(dlaid);
        }



        public static int getTrails(int id, int test)
        {
            return clsdataApplication.getTrails(id, test);
        }



        public static float getFees(int typeid)
        {

            return clsdataApplication.getFees(typeid);
        }




        public bool getTestType()
        {

            return clsdataApplication.getTestInfo(t.id, ref t.title, ref t.description, ref t.fees);
        }



        public static bool updateTestType(int id, decimal fees, string title, string desc)
        {

            return clsdataApplication.updateTestType(id, fees, title, desc);
        }


        public static bool getappTypeInfo(int id, ref int fees, ref string desc)
        {

            return clsdataApplication.getAppTypeinfo(id, ref fees, ref desc);
        }


        public static bool UpdateAppTypes(int id, decimal fees, string desc)
        {
            return clsdataApplication.UpdateAppType(id, fees, desc);

        }

        public static int getAppIdByDLID(int id)
        {
            return clsdataApplication.getAppointmentidbyDLID(id);
        }


        public static int TakeTest(int appid, bool result, string note, int user)
        {

            return clsdataApplication.TakeTest(appid, result, note, user);

        }

        public static DateTime getTestDate(int id)
        {
            return clsdataApplication.getTestdate(id);

        }



        public static bool lockTest(int id)
        {
            return clsdataApplication.lockTest(id);
        }



        public static bool checkIfHadLicenseByAppid(int id)
        {

            return clsdataApplication.checkIfHadLicenseByAppid(id);
        }

        public static bool checkIfHadLicense(int id)
        {

            return clsdataApplication.checkIfHadLicense(id);
        }

        public static bool checkIfLicenseAct(int id)
        {

            return clsdataApplication.checkIfLicenseAct(id);
        }

        public static bool changeLicenseActToFalse(int id)
        {
            return clsdataApplication.changeLicenseActToFalse(id);
        }


        public static int AddNewDriver(int personId, int user, DateTime creatingDate)
        {

            return clsdataApplication.AddNewDriver(personId, user, creatingDate);
        }

        public static int AddNewLicense(int AppID, int DriID, int licClass, DateTime issu, DateTime expir, string Notes, decimal fees, bool isAct, int IssuReason, int user)
        {

            return clsdataApplication.AddNewLicense(AppID, DriID, licClass, issu, expir, Notes, fees, isAct, IssuReason, user);
        }



        public static int getLicID(int id)
        {

            return clsdataApplication.GetLicenseClass(id);
        }



        public static int GetLicenseID(int Appid)
        {
            return clsdataApplication.GetLicenseID(Appid);

        }


        public static int GetDefaultLicenseExp(int id)
        {
            return clsdataApplication.GetDefaultLicenseExp(id);
        }


        public static int getDriID(int personID)
        {
            return clsdataApplication.GetDriId(personID);
        }


        public static int getPersonIDbyApp(int id)
        {
            return clsdataApplication.getPersonIDbyApp(id);
        }


        public static decimal GetLicenseFees(int id)
        {


            return clsdataApplication.GetLicenseFees(id);
        }

        public static decimal GetAppFees(int id)
        {


            return clsdataApplication.GetAppTypeFees(id);
        }


        public bool GetLicenseInfo(int LicenseID)
        {
            l.licID = LicenseID;

            return clsdataApplication.GetLicenseInfo(LicenseID, ref l.AppID, ref l.DriID, ref l.licClass, ref l.issu, ref l.expir, ref l.Notes, ref l.fees, ref l.isAct, ref l.IssuReason, ref l.user);
        }


        public bool GetInterLicenseInfo(int id)
        {


            return clsdataApplication.GetInterLicenseInfo(id, ref l.AppID, ref l.DriID, ref l.licID, ref l.issu, ref l.expir, ref l.isAct, ref l.user);
        }



        public static int getPersonIDbyDri(int id)
        {

            return clsdataApplication.getPersonIDbyDri(id);
        }


        public static int getPersonIDbyLicID(int id)
        {

            return clsdataApplication.getPersonIDbyLicID(id);
        }


        public static DataTable GetLocalLicenses(int driID)
        {
            return clsdataApplication.GetLocalLicenses(driID);
        }


        public static DataTable GetInterNationalLicenses(int driID)
        {
            return clsdataApplication.GetInterNationalLicenses(driID);

        }


        public static DataTable GetAllInterNationalLicenses()
        {

            return clsdataApplication.GetAllInterNationalLicenses();
        }

        public static DataTable getAllDriers()
        {

            return clsdataApplication.getAllDriers();
        }



        public static int AddNewInternationalLicense(int AppID, int DriID, int LocalLicID, DateTime issu, DateTime expir, bool isAct, int user)
        {
            return clsdataApplication.AddNewInternationalLicense(AppID, DriID, LocalLicID, issu, expir, isAct, user);
        }


        public static bool checkIfHadInternationalLicense(int id)
        {
            return clsdataApplication.checkIfHadInternationalLicense(id);
        }

        public static int GetInternationalLicenseID(int id)
        {

            return clsdataApplication.GetInternationalLicenseID(id);
        }


        public static int AddDetainLicense(int licID, DateTime date, decimal fees, int user)
        {

            return clsdataApplication.AddDetainLicense(licID, date, fees, user);
        }

        public static DataTable GetAllDetained()
        {
            return clsdataApplication.GetAllDetained();
        }


        public static int getDetainIDbyLicID(int id)
        {

            return clsdataApplication.getDetainIDbyLicID(id);
        }


        public static bool ReleaseLicense(int DetID, DateTime releaseDate, int user, int appID)
        {

            return clsdataApplication.ReleaseLicense(DetID, releaseDate, user, appID);

        }


        public static bool changeLicenseActTo(int id, bool Act)
        {
            return clsdataApplication.changeLicenseActTo(id, Act);
        }


        public static decimal GetDateandFeesDetain(int DetID, ref DateTime date)
        {
            return clsdataApplication.GetDateandFeesDetain(DetID,ref date);
        }

        public static int checkIfDetained(int id)
        {

            return clsdataApplication.checkIfDetained(id);

        }



    }
}
