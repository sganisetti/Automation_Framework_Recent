Feature: OrangeHRM

A short summary of the feature


Scenario:Valid User Login
	Given User Launches The Application
	When User Enters Username "Admin"
	And User Enters Password "admin123"
	And User Click on Login Button
	Then user verifys the HomePage

	Scenario:InValid User Login
	Given User Launches The Application
	When User Enters Username "Adminxxx"
	And User Enters Password "admin123456"
	And User Click on Login Button
	Then user got an Error
